using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteca_Wiki.Models;
using System.Linq;

namespace Biblioteca_Wiki.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CatalogoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Vista para INVITADOS
      public IActionResult Invitado(string search)
{
    var libros = _context.Libros
        .Include(l => l.Materia)
        .Include(l => l.Status)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        libros = libros.Where(l =>
            (!string.IsNullOrEmpty(l.Descripcion) && l.Descripcion.Contains(search)) ||
            (!string.IsNullOrEmpty(l.Autor) && l.Autor.Contains(search))
        );
    }

    return View(libros.ToList());
}


        // Vista para USUARIOS
        public IActionResult Usuario(string search)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Cuenta");

            var usuario = _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefault(u => u.Id == usuarioId);

            if (usuario == null)
                return RedirectToAction("Login", "Cuenta");

            var libros = _context.Libros
                .Include(l => l.Materia)
                .Include(l => l.Status)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                libros = libros.Where(l =>
                    (!string.IsNullOrEmpty(l.Descripcion) && l.Descripcion.Contains(search)) ||
                    (!string.IsNullOrEmpty(l.Autor) && l.Autor.Contains(search))
                );
            }

            ViewBag.Libros = libros.ToList();
            return View(usuario);
        }

        // Vista para ADMINISTRADORES
        public IActionResult Administrador(int id)
        {
            var admin = _context.Administradores.FirstOrDefault(a => a.Id == id);
            if (admin == null)
                return NotFound();

            return View(admin); // Carga Views/Catalogo/Administrador.cshtml
        }

    }
}
