using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace Biblioteca_Wiki.Controllers
{
    public class HomeController : Controller
    {
        // Página principal (vista general pública o de bienvenida)
        public IActionResult Index()
        {
            return View(); // Views/Home/Index.cshtml
        }

        // Vista del panel para USUARIO
        public IActionResult Usuario()
        {
            var rol = HttpContext.Session.GetString("Rol")?.ToLower();
            if (rol != "usuario")
                return RedirectToAction("Login", "Cuenta");

            return View("PanelUsuario"); // Views/Home/PanelUsuario.cshtml
        }

        // Vista del panel para ADMINISTRADOR
        public IActionResult PanelAdmin()
        {
            var rol = HttpContext.Session.GetString("Rol")?.ToLower();
            if (rol != "administrador")
                return RedirectToAction("Login", "Cuenta");

            return View("PanelAdmin"); // Views/Home/PanelAdmin.cshtml
        }

        // Vista del panel para ENCARGADO
        public IActionResult PanelEncargado()
        {
            var rol = HttpContext.Session.GetString("Rol")?.ToLower();
            if (rol != "encargado")
                return RedirectToAction("Login", "Cuenta");

            return View("PanelEncargado"); // Views/Home/PanelEncargado.cshtml
        }
    }
}
