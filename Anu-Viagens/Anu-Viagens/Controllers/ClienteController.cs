using Microsoft.AspNetCore.Mvc;

namespace Anu_Viagens.Controllers
{
    public class ClienteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
