using Demo.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Demo.BLL.DTOs;
using Route.Demo.Pl.ViewModels.DepartmentViewModels;
using Demo.BLL.Services.Interfaces;
using Demo.BLL.DTOs.DepartmentDtos;

namespace Route.Demo.Pl.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly ILogger<DepartmentController> _logger;
        private readonly IWebHostEnvironment _environment;

        public DepartmentController(IDepartmentService departmentService,
                                    ILogger<DepartmentController> logger,
                                    IWebHostEnvironment environment)
        {

            _departmentService = departmentService;
            _logger = logger;
            _environment = environment;
        }

        //Get BaseUrl/Department/Index
        [HttpGet]
        public IActionResult Index()
        {
            //ViewData["Msg01"] = "Hello From View Data";
            //ViewBag.Msg02 = "Hello From View Bag";


            ViewData["Department01"] = new DepartmentDto() { Name = "TestViewData" };
            ViewBag.Department02 = new DepartmentDto() { Name = "TestViewBag" };


            var departments = _departmentService.GetAllDepartmens();
            return View(departments);
        }

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentViewModel departmentModel)
        {
            if (ModelState.IsValid)
            {
                try
                {

                    var departmentDto = new CreatedDepartmentDto()
                    {
                        Code = departmentModel.Code,
                        Name = departmentModel.Name,
                        Description = departmentModel.Description,
                        DateOfCreation = departmentModel.DateOfCreation
                    };


                    int res = _departmentService.AddDepartment(departmentDto);
                    string msg;




                    if (res > 0) msg = $"Department {departmentModel.Name} Is Created Successfully"; //XXXXX
                    else msg = $"Department {departmentModel.Name} Is Not Created";


                    TempData["Message"] = msg;
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    //Log Exception

                    if (_environment.IsDevelopment())
                    {
                        //1) Devolpment => Log Error In Console And Return The Same View With Error Message

                        ModelState.AddModelError(string.Empty, ex.Message);
                        return View(departmentModel);

                    }
                    else
                    {
                        //2) Devolpment => Log Error In File | Table And Return The Same View With Error Message

                        //_logger.LogError(ex.Message);
                        return View(departmentModel);


                    }

                }
            }
            else return View(departmentModel);
        }
        #endregion
        #region Details


        [HttpGet]
        public IActionResult Details (int? id)
        {
            if (!id.HasValue) return BadRequest();
            var department = _departmentService.GetDepartmentById(id.Value);

            if (department is null) return NotFound();

            return View(department);


        }
        #endregion
        #region Edite


        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var departmnet = _departmentService.GetDepartmentById(id.Value); 
            //Detailed Department Dto

            if (departmnet is null) return NotFound();


            var deptViewModel = new DepartmentViewModel()
            {
                Id = departmnet.Id,
                Name = departmnet.Name,
                Code = departmnet.Code,
                DateOfCreation = departmnet.DateOfCreation,
                Description = departmnet.Description,
            };
            return View(deptViewModel); //Wait For Department Edit View Model
        }

        [HttpPost]
        public IActionResult Edit([FromRoute]int id, DepartmentViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);
            try
            {
                var updateDeptDto = new UpdateDepartmentDto()
                {
                    Id = id,
                    Code = viewModel.Code,
                    Name = viewModel.Name,
                    DateOfCreation = viewModel.DateOfCreation,
                    Description = viewModel.Description,
                };
                var res = _departmentService.UpdateDepartment(updateDeptDto);
                if (res > 0) return RedirectToAction(nameof(Index));
                return View(viewModel);
            }
            catch (Exception ex)
            {
                //Log Exception

                if (_environment.IsDevelopment())
                {
                    //1) Devolpment => Log Error In Console And Return The Same View With Error Message

                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View(viewModel);

                }
                else
                {
                    //2) Devolpment => Log Error In File | Table And Return The Same View With Error Message

                    //_logger.LogError(ex.Message);
                    return View(viewModel);


                }

            }
        }

        #endregion
        #region Delete


        //[HttpGet]
        //public IActionResult Delete(int? id)
        //{
        //    if (!id.HasValue) return BadRequest();
        //    var dept = _departmentService.GetDepartmentById(id.Value);
        //    if (dept is null) return NotFound();

        //    return View(dept);
        //}


        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool isDeleted = _departmentService.DeleteDepartment(id);
                if (isDeleted)
                    return RedirectToAction(nameof(Index));
                else ModelState.AddModelError(string.Empty, "Department Can't Be Deleted");
                return RedirectToAction(nameof(Delete), new { id });
            }
            catch (Exception ex)
            {
                //Log Exception

                if (_environment.IsDevelopment())
                {
                    //1) Devolpment => Log Error In Console And Return The Same View With Error Message

                    ModelState.AddModelError(string.Empty, ex.Message);
                    return RedirectToAction(nameof(Index));

                }
                else
                {
                    //2) Devolpment => Log Error In File | Table And Return The Same View With Error Message

                    //_logger.LogError(ex.Message);
                    return View("ErrorView",ex);


                }

            }


        }
        #endregion
    }
}
