using Demo_Assingment.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo_Assingment.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            //return View(); //Return View with the same name of action {index}
            //return View("Index"); //Return View with specific name
            //return View("Index", new Movie()); //Return View with specific name and model


            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ContactUs()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            return View();
        }
    }
}
