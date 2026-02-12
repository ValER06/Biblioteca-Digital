using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Biblioteca_Wiki.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Biblioteca_Wiki.Controllers
{
    public class AdministradorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int ESTADO_LIBRO_PRESTADO = 2;

        public AdministradorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Usuarios()
        {
            var usuarios = _context.Usuarios.Include(u => u.Rol).ToList();
            return View(usuarios);
        }

        public IActionResult Solicitudes()
        {
            var solicitudes = _context.Solicitudes.Include(s => s.Libro).Include(s => s.Usuario).ToList();
            return View(solicitudes);
        }

        public IActionResult Eventos()
        {
            var eventos = _context.Eventos.OrderByDescending(e => e.Fecha).ToList();
            return View(eventos);
        }

        public IActionResult EditarContacto()
        {
            var contacto = _context.Contacto.FirstOrDefault();
            if (contacto == null)
                return NotFound();
            return View(contacto);
        }

        [HttpPost]
        public IActionResult EditarContacto(Contacto contacto)
        {
            if (contacto == null)
                return BadRequest();

            var contactoExistente = _context.Contacto.FirstOrDefault();
            if (contactoExistente == null)
                return NotFound();

            contactoExistente.Telefono = contacto.Telefono;
            contactoExistente.Facebook = contacto.Facebook;
            contactoExistente.Instagram = contacto.Instagram;
            contactoExistente.Correo = contacto.Correo;
            contactoExistente.Direccion = contacto.Direccion;

            _context.SaveChanges();
            TempData["Mensaje"] = "Información actualizada.";
            return RedirectToAction("PanelAdmin", "Home");
        }

        public IActionResult DetalleUsuario(int id)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario == null)
                return NotFound();
            return View(usuario);
        }

        public IActionResult CambiarContrasenaUsuario(int id)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario == null)
                return NotFound();
            return View(usuario);
        }

        [HttpPost]
        public IActionResult CambiarContrasenaUsuario(int id, string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(nuevaContrasena))
            {
                TempData["Error"] = "La contraseña no puede estar vacía.";
                return RedirectToAction("CambiarContrasenaUsuario", new { id });
            }

            var usuario = _context.Usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null)
            {
                usuario.Contrasena = nuevaContrasena;
                _context.SaveChanges();
                TempData["Mensaje"] = "Contraseña actualizada.";
            }
            else
            {
                TempData["Error"] = "Usuario no encontrado.";
            }

            return RedirectToAction("Usuarios");
        }

        public IActionResult EstadisticasUsuario(int id)
        {
            var prestamos = _context.Prestamos
                .Include(p => p.Libro)
                .Where(p => p.UsuarioId == id)
                .ToList();

            var usuario = _context.Usuarios.Find(id);
            if (usuario == null)
                return NotFound();

            ViewBag.Usuario = usuario;
            return View(prestamos);
        }

        [HttpPost]
        public IActionResult AceptarSolicitud(int idSolicitud, DateTime fechaPrestamo, DateTime fechaDevolucion)
        {
            var solicitud = _context.Solicitudes
                .Include(s => s.Libro)
                .Include(s => s.Usuario)
                .FirstOrDefault(s => s.Id == idSolicitud);

            if (solicitud == null || solicitud.Libro == null || solicitud.Usuario == null)
                return NotFound();

            solicitud.FechaPrestamo = fechaPrestamo;
            solicitud.FechaDevolucion = fechaDevolucion;
            solicitud.Estado = "Aceptado";

            solicitud.Libro.IdStatus = ESTADO_LIBRO_PRESTADO;

            _context.Actividades.Add(new Actividad
            {
                UsuarioId = solicitud.UsuarioId,
                Mensaje = $"📚 Tu solicitud de préstamo para el libro '{solicitud.Libro.Descripcion}' fue aceptada. Recógelo antes de: {fechaPrestamo:dd/MM/yyyy}",
                Fecha = DateTime.Now
            });

            _context.SaveChanges();
            return RedirectToAction("Solicitudes");
        }

        public IActionResult EditarFondo()
        {
            var fondo = _context.Configuraciones.FirstOrDefault(c => c.Clave == "Fondo");
            if (fondo == null)
                return NotFound();
            return View(fondo);
        }

        [HttpPost]
        public IActionResult EditarFondo(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return BadRequest();

            var fondo = _context.Configuraciones.FirstOrDefault(c => c.Clave == "Fondo");
            if (fondo != null)
            {
                fondo.Valor = valor;
                _context.SaveChanges();
            }
            return RedirectToAction("PanelAdmin", "Home");
        }
    }
}
