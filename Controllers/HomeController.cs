using Microsoft.AspNetCore.Mvc;
using EmployeeManagementApp.Models;

namespace EmployeeManagementApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Greeting = GetGreeting();
        HttpContext.Session.SetString("EmployeeID", "E123");
        Response.Cookies.Append("LastLogin", DateTime.Now.ToString());
        return View("MyView");
    }

    private string GetGreeting()
    {
        var hour = DateTime.Now.Hour;
        if (hour < 12) return "Good Morning ☀️";
        if (hour < 17) return "Good Afternoon 🌤️";
        return "Good Evening 🌇";
    }

    public IActionResult Welcome()
    {
        var department = HttpContext.Request.Query["department"].ToString();
        ViewBag.Department = string.IsNullOrEmpty(department) ? "General" : department;
        return View();
    }

    public IActionResult Salary()
    {
        // Async example for fetching salary conversion rates (dummy)
        ViewBag.Rates = new Dictionary<string, decimal>
        {
            {"USD", 1},
            {"EUR", 0.92M},
            {"INR", 82.5M}
        };
        return View();
    }

    [HttpPost]
    public IActionResult SetHiddenField(string token)
    {
        ViewBag.HiddenToken = token;
        return RedirectToAction("Index");
    }
}
