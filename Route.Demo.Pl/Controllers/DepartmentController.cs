using Demo.DAL.Models;
using Demo.BLL;

namespace Route.Demo.Pl.Controllers
{
    public class DepartmentController 
    {
        //DepartmentService departmentService Used Across All Action
        //EmployeeService --> Assign Manager : This Service Needed Only For One Action
        public DepartmentController(DepartmentService departmentService) //Call Service Department Service
        {
            
        }//Ask CLR To Create Object From DepartmentService
    }
}
