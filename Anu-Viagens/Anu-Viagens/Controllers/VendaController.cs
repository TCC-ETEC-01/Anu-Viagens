using Microsoft.AspNetCore.Mvc;

namespace Anu_Viagens.Controllers
{
    public class VendaController : Controller
    {
        [HttpGet]
        public IActionResult Venda()
        {
            return View();
        }

    }
}
