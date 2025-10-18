using Demo.BLL.DTOs.DepartmentDtos;
using Demo.BLL.DTOs.EmployeeDtos;
using Demo.BLL.Services.Classes;
using Demo.BLL.Services.Interfaces;
using Demo.DAL.Models.EmployeeModel;
using Demo.DAL.Models.Shared.Enums;
using Microsoft.AspNetCore.Mvc;
using Route.Demo.Pl.ViewModels.EmployeeViewModel;

namespace Route.Demo.Pl.Controllers
{
    public class EmployeesController(IEmployeeService _employeeService, 
                                     IWebHostEnvironment _environment
                                     ) : Controller
    {

        public IActionResult Index( string? EmployeeSearchName)//Model Binding
        {
            var employees = _employeeService.GetAllEmployees(EmployeeSearchName);//Local Filter
            return View(employees);
        }

        #region Create
        [HttpGet]
        public IActionResult Create(/*[FromServices]IDepartmentService _departmentService*/)
        {
            //ViewData["Departments"] = _departmentService.GetAllDepartmens();
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var dto = new CreatedEmployeeDto()
                    {
                        Name = model.Name,
                        Email = model.Email,
                        Age = model.Age,
                        Address = model.Address,
                        DepartmentId = model.DepartmentId,
                        EmployeeType = model.EmployeeType,
                        Gender = model.Gender,
                        HiringDate = model.HiringDate,
                        IsActive = model.IsActive,
                        PhoneNumber = model.PhoneNumber,
                        Salary = model.Salary,
                        Image = model.Image
                    };


                    int res = _employeeService.AddEmployee(dto);
                    if (res > 0) return RedirectToAction(nameof(Index)); //XXXXX
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee Can't Be Added");
                        return View(model);
                    }
                }
                catch (Exception ex)
                {
                    //Log Exception

                    if (_environment.IsDevelopment())
                    {
                        //1) Devolpment => Log Error In Console And Return The Same View With Error Message

                        ModelState.AddModelError(string.Empty, ex.Message);
                        return View(model);

                    }
                    else
                    {
                        //2) Devolpment => Log Error In File | Table And Return The Same View With Error Message

                        //_logger.LogError(ex.Message);
                        return View(model);


                    }

                }
            }
            else return View(model);
        }
        #endregion
        #region Details
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var emp = _employeeService.GetEmployeeById(id.Value);

            if (emp is null) return NotFound();

            return View(emp);
        }
        #endregion
        #region Edit
        [HttpGet]
        public IActionResult Edit (int? id)
        {
            if (!id.HasValue) return BadRequest();//400
            var emp = _employeeService.GetEmployeeById(id.Value);

            if (emp is null) return NotFound();//404

            var dto = new EmployeeViewModel()
            {
                Name = emp.Name,
                Age = emp.Age,
                Address = emp.Address,
                Email = emp.Email,
                PhoneNumber = emp.PhoneNumber,
                Salary = emp.Salary,
                HiringDate = emp.HiringDate,
                IsActive = emp.IsActive,
                EmployeeType = Enum.Parse<EmployeeType>(emp.EmployeeType),
                Gender = Enum.Parse<Gender>(emp.Gender),
                DepartmentId = emp.DepartmentId
            };

            return View(dto);
        }
        [HttpPost]
        public IActionResult Edit([FromRoute] int id, EmployeeViewModel model)
        {
            

            if (!ModelState.IsValid) return View(model);
            try
            {
                var dto = new UpdatedEmployeeDto()
                {
                    Id = id,
                    Name = model.Name,
                    Email = model.Email,
                    Age = model.Age,
                    Address = model.Address,
                    DepartmentId = model.DepartmentId,
                    EmployeeType = model.EmployeeType,
                    Gender = model.Gender,
                    HiringDate = model.HiringDate,
                    IsActive = model.IsActive,
                    PhoneNumber = model.PhoneNumber,
                    Salary = model.Salary
                };


                var res = _employeeService.UpdateEmployee(dto);
                if (res > 0) return RedirectToAction(nameof(Index));
                return View(dto);
            }
            catch (Exception ex)
            {
                //Log Exception

                if (_environment.IsDevelopment())
                {
                    //1) Devolpment => Log Error In Console And Return The Same View With Error Message

                    ModelState.AddModelError(string.Empty, ex.Message);
                    return View(model);

                }
                else
                {
                    //2) Devolpment => Log Error In File | Table And Return The Same View With Error Message

                    //_logger.LogError(ex.Message);
                    return View(model);


                }

            }

        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool isDeleted = _employeeService.DeleteEmployee(id);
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
                    return View("ErrorView", ex);


                }

            }
        } 
        #endregion
    }
}
