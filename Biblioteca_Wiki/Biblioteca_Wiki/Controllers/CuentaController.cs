using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Biblioteca_Wiki.Models;
using Microsoft.Extensions.Options;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Net;
using System.Net.Mail;

namespace Biblioteca_Wiki.Controllers
{
    public class CuentaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly SmtpSettings _smtpSettings;  // Inyectamos SmtpSettings

        // Constructor modificado para inyectar SmtpSettings
        public CuentaController(ApplicationDbContext context, IOptions<SmtpSettings> smtpSettings)
        {
            _context = context;
            _smtpSettings = smtpSettings.Value;  // Accedemos a los valores de SmtpSettings
        }

        // Vista de Login (GET)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Registro de usuario con foto (GET y POST combinados)
        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        // Registro de usuario con foto (POST)
        [HttpPost]
        public async Task<IActionResult> Registrar(Usuario model, IFormFile FotoPerfil)
        {
            if (FotoPerfil != null && FotoPerfil.Length > 0)
            {
                var fileName = Path.GetFileName(FotoPerfil.FileName);
                var filePath = Path.Combine("wwwroot/img/perfiles", fileName);

                // Verificar si la carpeta existe, si no, crearla
                var directoryPath = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                // Guardar la imagen en el servidor
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await FotoPerfil.CopyToAsync(stream);
                }

                // Asignar la URL de la foto al modelo
                model.FotoPerfilUrl = "/img/perfiles/" + fileName; // Requiere propiedad en Usuario.cs
            }

            if (ModelState.IsValid)
            {
                _context.Usuarios.Add(model);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "Registro exitoso";
                return RedirectToAction("Login");
            }

            TempData["Error"] = "Hubo un error al registrar el usuario.";
            return View(model);
        }

        // Marcar notificación como leída
        [HttpPost]
        public IActionResult MarcarLeida(int id)
        {
            var notificacion = _context.Actividades.FirstOrDefault(a => a.Id == id);
            if (notificacion != null)
            {
                notificacion.Leida = true; // Asegúrate que Actividad tenga public bool Leida { get; set; }
                _context.SaveChanges();
            }
            return RedirectToAction("Notificaciones");
        }

        // Login con roles (POST)
        [HttpPost]
        public IActionResult Login(string correo, string contrasena, string rol)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena) || string.IsNullOrWhiteSpace(rol))
            {
                ViewBag.Error = "Todos los campos son obligatorios.";
                return View();
            }

            if (rol == "2") // Usuario
            {
                var usuario = _context.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefault(u => u.Correo == correo && u.Contrasena == contrasena);

                if (usuario == null)
                {
                    ViewBag.Error = "Usuario no encontrado o credenciales incorrectas.";
                    return View();
                }

                HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
                HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre ?? "");
                HttpContext.Session.SetString("Rol", usuario.Rol?.Descripcion.ToLower() ?? "usuario");

                return RedirectToAction("Usuario", "Catalogo", new { id = usuario.Id });
            }
            else if (rol == "3") // Administrador
            {
                var admin = _context.Administradores
                    .FirstOrDefault(a => a.Correo == correo && a.Contrasena == contrasena);

                if (admin == null)
                {
                    ViewBag.Error = "Administrador no encontrado o credenciales incorrectas.";
                    return View();
                }

                HttpContext.Session.SetInt32("AdminId", admin.Id);
                HttpContext.Session.SetString("AdminNombre", admin.Nombre ?? "");
                HttpContext.Session.SetString("Rol", "administrador");

                return RedirectToAction("PanelAdmin", "Home");
            }
            else
            {
                ViewBag.Error = "Rol inválido.";
                return View();
            }
        }

        // Cerrar sesión
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Ver información del usuario
    public IActionResult InformacionUsuario()
{
    int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
    if (usuarioId == null) return RedirectToAction("Login");

    var usuario = _context.Usuarios.FirstOrDefault(u => u.Id == usuarioId);
    return View(usuario);  // Pasa el modelo usuario a la vista
}


        // Cambiar contraseña (GET)
        [HttpGet]
        public IActionResult CambiarContrasena()
        {
            return View();
        }

        // Cambiar contraseña (POST)
        [HttpPost]
        public IActionResult CambiarContrasena(string nuevaContrasena)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null) return RedirectToAction("Login");

            var usuario = _context.Usuarios.Find(usuarioId);
            if (usuario != null)
            {
                usuario.Contrasena = nuevaContrasena;
                _context.SaveChanges();
            }

            TempData["Mensaje"] = "Contraseña actualizada correctamente.";
            return RedirectToAction("InformacionUsuario");
        }

        // Eliminar cuenta
        public IActionResult EliminarCuenta()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null) return RedirectToAction("Login");

            var usuario = _context.Usuarios.Find(usuarioId);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();
            }

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Notificaciones
        public IActionResult Notificaciones()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null) return RedirectToAction("Login");

            var notificaciones = _context.Actividades
                .Where(a => a.UsuarioId == usuarioId)
                .OrderByDescending(a => a.Fecha)
                .ToList();

            return View(notificaciones);
        }

        // Panel del administrador
        public IActionResult PanelAdmin()
        {
            var rol = HttpContext.Session.GetString("Rol");
            if (rol != "administrador")
                return RedirectToAction("Login");

            return View("PanelAdmin");
        }

        // Acción MiBiblioteca
        public IActionResult MiBiblioteca()
        {
            // Obtener el ID del usuario logueado (desde sesión)
            int usuarioId = HttpContext.Session.GetInt32("UsuarioId") ?? 0;

            if (usuarioId == 0)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            // Lista de préstamos con relación a Libros
            var prestamos = _context.Prestamos
                .Include(p => p.Libro)
                .Where(p => p.UsuarioId == usuarioId)
                .ToList();

            // Lista de favoritos con relación a Libros
            var favoritos = _context.Favoritos
                .Include(f => f.Libro)
                .Where(f => f.UsuarioId == usuarioId)
                .Select(f => f.Libro)
                .ToList();

            // Pasamos la tupla (prestamos, favoritos)
            return View((prestamos, favoritos));
        }

        // Recuperación de Contraseña
        [HttpPost]
        public async Task<IActionResult> RecuperarContrasena(RecuperarContrasenaModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var correo = model.Correo;

            try
            {
                var smtpClient = new SmtpClient(_smtpSettings.Host)
                {
                    Port = _smtpSettings.Port,
                    Credentials = new NetworkCredential(_smtpSettings.Username, _smtpSettings.Password),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.FromEmail),
                    Subject = "Recuperación de Contraseña",
                    Body = $"Haz clic en el siguiente enlace para recuperar tu contraseña: http://localhost:5024/Cuenta/RestablecerContrasena?correo={correo}",
                    IsBodyHtml = true
                };

                mailMessage.To.Add(correo);
                await smtpClient.SendMailAsync(mailMessage);

                TempData["Success"] = "Te hemos enviado un enlace de recuperación a tu correo.";
                return RedirectToAction("RecuperarContrasena");
            }
            catch (Exception)
            {
                TempData["Error"] = "Hubo un problema al enviar el correo.";
                return RedirectToAction("RecuperarContrasena");
            }
        }
    }
}
