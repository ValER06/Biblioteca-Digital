using Microsoft.AspNetCore.Mvc;
using Biblioteca_Wiki.Models;
using System;
using System.Linq;

namespace Biblioteca_Wiki.Controllers
{
    public class ContactoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View("~/Views/Contacto/Index.cshtml");
        }

        [HttpPost]
        public IActionResult EnviarDonacion(int Cantidad, DateTime FechaEntrega)
        {
            if (Cantidad <= 0)
            {
                TempData["Error"] = "La cantidad de libros debe ser mayor a 0.";
                return RedirectToAction("Index");
            }

            var mensaje = $"Un usuario quiere donar {Cantidad} libro(s). Fecha: {FechaEntrega.ToShortDateString()}";
            var adminIds = _context.Administradores.Select(a => a.Id).ToList();

            foreach (var id in adminIds)
            {
                _context.Actividades.Add(new Actividad
                {
                    UsuarioId = id,
                    Mensaje = mensaje,
                    Fecha = DateTime.Now
                });
            }

            _context.SaveChanges();
            TempData["Mensaje"] = "Tu solicitud de donación fue enviada.";
            return RedirectToAction("Index");
        }
    }
}
