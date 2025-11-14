
using Microsoft.AspNetCore.Mvc;

namespace RoomyaFE.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
