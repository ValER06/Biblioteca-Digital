using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Biblioteca_Wiki.Controllers
{
    public class SolicitudesController : Controller
    {
        // Enviar solicitud de libro
        [HttpPost]
        public IActionResult EnviarSolicitud(int libroId)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            var nombre = HttpContext.Session.GetString("UsuarioNombre");
            var correo = HttpContext.Session.GetString("UsuarioCorreo");

            if (usuarioId == null)
            {
                TempData["Error"] = "Debes iniciar sesión para enviar una solicitud.";
                return RedirectToAction("Login", "Cuenta");
            }

            // Aquí se podría guardar la solicitud en la base de datos o enviar un correo al encargado

            TempData["Mensaje"] = "Tu solicitud fue enviada exitosamente.";
            return RedirectToAction("Usuario", "Catalogo", new { id = usuarioId });
        }
    }
}
