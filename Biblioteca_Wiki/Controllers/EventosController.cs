using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Biblioteca_Wiki.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Biblioteca_Wiki.Controllers
{
    public class EventosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Listado de eventos
        public IActionResult Index()
        {
            var eventos = _context.Eventos.OrderByDescending(e => e.Fecha).ToList();
            return View(eventos);
        }

        // Crear evento (GET)
        [HttpGet]
        public IActionResult Crear()
        {
            string rol = HttpContext.Session.GetString("Rol")?.ToLower() ?? "";
            if (rol != "administrador") return RedirectToAction("Login", "Cuenta");
            return View();
        }

        // Crear evento (POST)
        [HttpPost]
        public async Task<IActionResult> Crear(Evento evento, IFormFile Imagen)
        {
            string rol = HttpContext.Session.GetString("Rol")?.ToLower() ?? "";
            if (rol != "administrador") return RedirectToAction("Login", "Cuenta");

            if (Imagen != null && Imagen.Length > 0)
            {
                var nombreArchivo = "Ev_" + Guid.NewGuid().ToString() + Path.GetExtension(Imagen.FileName);
                var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/eventos", nombreArchivo);

                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    await Imagen.CopyToAsync(stream);
                }

                evento.ImagenRuta = "/images/eventos/" + nombreArchivo;
            }

            evento.Fecha = DateTime.Now;
            _context.Eventos.Add(evento);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Evento creado exitosamente.";
            return RedirectToAction("Index");
        }

        // Confirmar asistencia
        [HttpPost]
        public IActionResult ConfirmarAsistencia(int idEvento, bool asistira)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
                return RedirectToAction("Login", "Cuenta");

            var yaRegistrado = _context.Asistencias
                .FirstOrDefault(a => a.UsuarioId == usuarioId && a.EventoId == idEvento);

            if (yaRegistrado == null)
            {
                _context.Asistencias.Add(new Asistencia
                {
                    UsuarioId = usuarioId.Value,
                    EventoId = idEvento,
                    Asistira = asistira
                });
                _context.SaveChanges();
            }

            TempData["Mensaje"] = "Tu asistencia ha sido registrada.";
            return RedirectToAction("Index");
        }

        // Ver asistentes a un evento
        public IActionResult VerAsistencias(int id)
        {
            string rol = HttpContext.Session.GetString("Rol")?.ToLower() ?? "";
            if (rol != "administrador") return RedirectToAction("Login", "Cuenta");

            var asistentes = _context.Asistencias
                .Include(a => a.Usuario)
                .Where(a => a.EventoId == id)
                .ToList();

            return View(asistentes);
        }
    }
}
