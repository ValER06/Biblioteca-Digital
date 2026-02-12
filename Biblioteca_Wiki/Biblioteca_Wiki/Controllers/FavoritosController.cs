using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Biblioteca_Wiki.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Biblioteca_Wiki.Controllers
{
    public class FavoritosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoritosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Agregar libro a favoritos
        [HttpPost]
        public IActionResult Agregar(int libroId)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            var yaExiste = _context.Favoritos
                .Any(f => f.LibroId == libroId && f.UsuarioId == usuarioId);

            if (!yaExiste)
            {
                var favorito = new Favorito
                {
                    UsuarioId = usuarioId.Value,
                    LibroId = libroId
                };
                _context.Favoritos.Add(favorito);
                _context.SaveChanges();
                TempData["Mensaje"] = "Libro agregado a favoritos.";
            }
            else
            {
                TempData["Mensaje"] = "Este libro ya está en tus favoritos.";
            }

            return RedirectToAction("FavoritosUsuario");
        }

        // Vista de favoritos del usuario
        public IActionResult FavoritosUsuario()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Cuenta");

            var favoritos = _context.Favoritos
                .Where(f => f.UsuarioId == usuarioId)
                .Include(f => f.Libro)
                .Select(f => f.Libro)
                .ToList();

            return View("~/Views/Favoritos/FavoritosUsuario.cshtml", favoritos);  // Ruta explícita a la vista de FavoritosUsuario
        }

        // Vista de favoritos (modo sesión JSON)
        public IActionResult Index()
        {
            var rol = HttpContext.Session.GetString("UsuarioRol") ?? "Invitado";
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null || rol == "Invitado")
            {
                ViewBag.Mensaje = "No tienes privilegios para ver favoritos. Por favor, inicia sesión o regístrate.";
                return View("SinPermisos");
            }

            var favoritosJson = HttpContext.Session.GetString("Favoritos");
            var favoritos = string.IsNullOrEmpty(favoritosJson)
                ? new List<int>()
                : JsonSerializer.Deserialize<List<int>>(favoritosJson) ?? new List<int>();

            var librosFavoritos = _context.Libros
                .Include(l => l.Materia)
                .Include(l => l.Status)
                .Where(l => favoritos.Contains(l.IdLibro))
                .ToList();

            return View(librosFavoritos);
        }
    }
}
