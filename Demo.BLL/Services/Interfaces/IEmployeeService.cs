using Demo.BLL.DTOs;
using Demo.BLL.DTOs.DepartmentDtos;
using Demo.BLL.DTOs.EmployeeDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Services.Interfaces
{
    public interface IEmployeeService
    {
        IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName, bool withTracking = false);
        EmployeeDetailsDto? GetEmployeeById(int id);

        int AddEmployee(CreatedEmployeeDto dto);
        int UpdateEmployee(UpdatedEmployeeDto dto);
        bool DeleteEmployee(int id);

    }
}
