using Microsoft.AspNetCore.Mvc;

namespace CatalogApi.Client.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}