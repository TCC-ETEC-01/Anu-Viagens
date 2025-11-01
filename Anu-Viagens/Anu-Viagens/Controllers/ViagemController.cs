using Microsoft.AspNetCore.Mvc;

namespace Anu_Viagens.Controllers
{
    public class ViagemController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
