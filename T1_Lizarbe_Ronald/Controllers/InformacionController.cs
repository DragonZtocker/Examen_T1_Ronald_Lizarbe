using Microsoft.AspNetCore.Mvc;

namespace T1_Lizarbe_Ronald.Controllers
{
    // Pregunta 4: 3 pestañas adicionales con información de distribuidores
    // conocidos en el Perú y el Mundo (títulos, párrafos, imágenes y videos reales).
    public class InformacionController : Controller
    {
        // Pestaña 1
        public IActionResult Peru() => View();

        // Pestaña 2
        public IActionResult Mundo() => View();

        // Pestaña 3
        public IActionResult Tecnologia() => View();
    }
}
