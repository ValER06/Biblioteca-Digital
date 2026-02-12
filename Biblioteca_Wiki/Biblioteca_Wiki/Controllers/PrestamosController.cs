using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Biblioteca_Wiki.Models;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca_Wiki.Controllers
{
    public class PrestamosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PrestamosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Ver solicitudes de préstamo (solo encargado)
        public IActionResult VerSolicitudes()
        {
            string rol = HttpContext.Session.GetString("Rol")?.ToLower() ?? "";

            if (rol != "encargado")
                return RedirectToAction("Login", "Cuenta");

            var solicitudes = _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Libro)
                .Where(p => p.Estado == "Solicitado")
                .OrderByDescending(p => p.FechaSolicitud)
                .ToList();

            return View("PrestamosPendientes", solicitudes);
        }

        // Aceptar préstamo
        [HttpPost]
        public IActionResult AceptarPrestamo(int prestamoId, DateTime fechaPrestamo, DateTime fechaDevolucion)
        {
            string rol = HttpContext.Session.GetString("Rol")?.ToLower() ?? "";
            if (rol != "encargado") return RedirectToAction("Login", "Cuenta");

            var prestamo = _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .FirstOrDefault(p => p.Id == prestamoId);

            if (prestamo == null) return NotFound();

            prestamo.FechaPrestamo = fechaPrestamo;
            prestamo.FechaDevolucion = fechaDevolucion;
            prestamo.Estado = "Prestado";

            var libro = prestamo.Libro;
            if (libro != null)
            {
                libro.IdStatus = 2; // 2 = Prestado
            }

            _context.Actividades.Add(new Actividad
            {
                UsuarioId = prestamo.UsuarioId,
                Mensaje = $"Tu préstamo del libro '{libro?.Descripcion}' fue aprobado. Recógelo antes de {fechaPrestamo:dd/MM/yyyy}.",
                Fecha = DateTime.Now
            });

            _context.SaveChanges();

            TempData["Mensaje"] = "Préstamo aceptado y notificado.";
            return RedirectToAction("VerSolicitudes");
        }

        // Solicitar préstamo como usuario
        [HttpPost]
        public IActionResult SolicitarPrestamo(int libroId)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null) return RedirectToAction("Login", "Cuenta");

            var prestamo = new Prestamo
            {
                UsuarioId = usuarioId.Value,
                LibroId = libroId,
                FechaSolicitud = DateTime.Now,
                Estado = "Solicitado"
            };

            _context.Prestamos.Add(prestamo);

            // Notificar a los encargados
            var encargados = _context.Usuarios
                .Where(u => u.Rol != null && u.Rol.Descripcion.ToLower() == "encargado")
                .ToList();

            foreach (var e in encargados)
            {
                _context.Actividades.Add(new Actividad
                {
                    UsuarioId = e.Id,
                    Mensaje = $"Nueva solicitud de préstamo del libro ID {libroId}",
                    Fecha = DateTime.Now
                });
            }

            _context.SaveChanges();

            TempData["Mensaje"] = "Tu solicitud fue enviada. Puedes recogerlo en 1 día.";
            return RedirectToAction("Usuario", "Catalogo");
        }

        // Ver historial de préstamos del usuario
        public IActionResult Historial()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null) return RedirectToAction("Login", "Cuenta");

            var historial = _context.Prestamos
                .Include(p => p.Libro)
                .Where(p => p.UsuarioId == usuarioId)
                .OrderByDescending(p => p.FechaSolicitud)
                .ToList();

            // Verificar libros no devueltos
            foreach (var p in historial)
            {
                if (p.Estado == "Prestado" && p.FechaDevolucion.HasValue && DateTime.Now > p.FechaDevolucion.Value)
                {
                    p.Estado = "No devuelto";
                }
            }

            _context.SaveChanges();

            return View("HistorialUsuario", historial);
        }
    }
}
