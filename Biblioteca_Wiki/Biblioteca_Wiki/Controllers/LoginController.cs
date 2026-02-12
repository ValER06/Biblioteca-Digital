using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Biblioteca_Wiki.Models;
using System.Linq;

namespace Biblioteca_Wiki.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Login
        [HttpGet]
        public IActionResult Index()
        {
            return View(); // Muestra la vista Login.cshtml
        }

        // POST: /Login
        [HttpPost]
        public IActionResult Index(string correo, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
            {
                ViewBag.Error = "Todos los campos son obligatorios.";
                return View();
            }

            var usuario = _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefault(u =>
                    (u.Correo ?? "").Trim() == correo.Trim() &&
                    (u.Contrasena ?? "").Trim() == contrasena.Trim());

            if (usuario == null)
            {
                ViewBag.Error = "Credenciales incorrectas o usuario no registrado.";
                return View();
            }

            // Guardar datos en sesión
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre ?? "");
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol?.Descripcion ?? "usuario");

            string rol = usuario.Rol?.Descripcion?.ToLower() ?? "usuario";

            return rol switch
            {
                "administrador" => RedirectToAction("PanelAdmin", "Home"),
                "usuario" => RedirectToAction("Usuario", "Catalogo"),
                "encargado" => RedirectToAction("PanelEncargado", "Home"),
                _ => RedirectToAction("Index", "Home"),
            };
        }

        // Cerrar sesión
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
