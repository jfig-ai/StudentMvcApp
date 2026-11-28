using Microsoft.AspNetCore.Mvc;

namespace StudentMvcApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Stud1() => View();

    public IActionResult Stud2() => View();

    public IActionResult Error() => View();
}
