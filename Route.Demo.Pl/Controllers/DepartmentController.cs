using Demo.DAL.Models;
using Demo.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Route.Demo.Pl.Controllers
{
    public class DepartmentController(IDepartmentService _departmentService) : Controller 
    {
        //Get BaseUrl/Department/Index
        [HttpGet]
        public IActionResult Index()
        {
            var departments = _departmentService.GetAllDepartmens();
            return View(departments);
        }
    }
}
