using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Biblioteca_Wiki.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Biblioteca_Wiki.Controllers
{
    public class LibrosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LibrosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =======================
        // VISTA: AGREGAR LIBRO
        // =======================
        [HttpGet]
        public IActionResult Agregar()
        {
            ViewBag.Materias = _context.Materias.ToList();
            ViewBag.Editoras = _context.Editoriales.ToList();
            ViewBag.Lugares = _context.Lugares.ToList();
            ViewBag.Statuses = _context.Statuses.ToList();
            ViewBag.Rangos = _context.Rangos.ToList();

            return View("AgregarLibro");
        }

        // =======================
        // POST: AGREGAR LIBRO
        // =======================
        [HttpPost]
        public async Task<IActionResult> AgregarLibro(
            Libro libro,
            IFormFile Imagen,
            string? NuevaMateria,
            string? NuevoRango,
            string? NuevaEditorial,
            string? NuevoLugar)
        {
            // Crear nuevas opciones si el usuario eligió "otro"
            if (!string.IsNullOrWhiteSpace(NuevaMateria))
            {
                var nueva = new Materia { Descripcion = NuevaMateria };
                _context.Materias.Add(nueva);
                await _context.SaveChangesAsync();
                libro.IdMateria = nueva.IdMateria;
            }

            if (!string.IsNullOrWhiteSpace(NuevoRango))
            {
                var nuevo = new Rango { Descripcion = NuevoRango };
                _context.Rangos.Add(nuevo);
                await _context.SaveChangesAsync();
                libro.IdRango = nuevo.IdRango;
            }

            if (!string.IsNullOrWhiteSpace(NuevaEditorial))
            {
                var nuevo = new Editorial { Nombre = NuevaEditorial };
                _context.Editoriales.Add(nuevo);
                await _context.SaveChangesAsync();
                libro.IdEditorial = nuevo.Id.ToString();
            }

            if (!string.IsNullOrWhiteSpace(NuevoLugar))
            {
                var nuevo = new Lugar { Nombre = NuevoLugar };
                _context.Lugares.Add(nuevo);
                await _context.SaveChangesAsync();
                libro.IdLugar = nuevo.Id.ToString();
            }

            // Guardar imagen
            if (Imagen != null && Imagen.Length > 0)
            {
                var nombreArchivo = "Lib_" + Guid.NewGuid().ToString() + Path.GetExtension(Imagen.FileName);
                var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/libros", nombreArchivo);

                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    await Imagen.CopyToAsync(stream);
                }

                libro.ImagenRuta = "/images/libros/" + nombreArchivo;
            }

            libro.FechaRegistro = DateTime.Now;
            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Libro agregado correctamente.";
            return RedirectToAction("PanelAdmin", "Home");
        }

        // =======================
        // VISTA: CATÁLOGO ADMIN
        // =======================
        public IActionResult CatalogoAdmin()
        {
            var rol = HttpContext.Session.GetString("Rol")?.ToLower();
            if (rol != "administrador")
                return RedirectToAction("Login", "Cuenta");

            var libros = _context.Libros.ToList();
            return View(libros);
        }

        // =======================
        // AGREGAR A FAVORITOS
        // =======================
        [HttpPost]
        public IActionResult AgregarAFavoritos(int idLibro)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Cuenta");

            bool yaExiste = _context.Favoritos
                .Any(f => f.UsuarioId == usuarioId && f.LibroId == idLibro);

            if (!yaExiste)
            {
                _context.Favoritos.Add(new Favorito
                {
                    UsuarioId = usuarioId.Value,
                    LibroId = idLibro
                });
                _context.SaveChanges();
                TempData["Mensaje"] = "Libro agregado a favoritos.";
            }
            else
            {
                TempData["Mensaje"] = "Este libro ya está en favoritos.";
            }

            return RedirectToAction("FavoritosUsuario");
        }

        // =======================
        // VISTA: FAVORITOS USUARIO
        // =======================
        public IActionResult FavoritosUsuario()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Cuenta");

            var favoritos = _context.Favoritos
                .Where(f => f.UsuarioId == usuarioId)
                .Include(f => f.Libro)
                .ToList();

            return View(favoritos);
        }

        // =======================
        // VISTA: CATÁLOGO GENERAL
        // =======================
        public IActionResult Catalogo()
        {
            var libros = _context.Libros.ToList();
            return View(libros);
        }

        // =======================
        // VISTA: DETALLE DEL LIBRO
        // =======================
        public IActionResult Detalle(int id)
        {
            var libro = _context.Libros.FirstOrDefault(l => l.IdLibro == id);
            if (libro == null)
                return NotFound();

            return View(libro);
        }
    }
}
