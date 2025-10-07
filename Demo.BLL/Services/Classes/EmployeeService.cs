using AutoMapper;
using Demo.BLL.DTOs.DepartmentDtos;
using Demo.BLL.DTOs.EmployeeDtos;
using Demo.BLL.Services.Interfaces;
using Demo.DAL.Models.EmployeeModel;
using Demo.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Services.Classes
{
    public class EmployeeService(IEmployeeRepository _employeeRepository , IMapper _mapper) : IEmployeeService
    {
        public IEnumerable<EmployeeDto> GetAllEmployees(bool withTracking = false)
        {
            var employees = _employeeRepository.GetAll();
            return _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees); ;
        }

        public EmployeeDetailsDto? GetEmployeeById(int id)
        {
            var employee = _employeeRepository.GetByID(id);

            return employee is null ? null : _mapper.Map<EmployeeDetailsDto>(employee);
        }

        public int AddEmployee(CreatedEmployeeDto dto)
        {
            var emplyee = _mapper.Map<Employee>(dto);
            return _employeeRepository.Add(emplyee);
        }
        public int UpdateEmployee(UpdatedEmployeeDto dto)
        {
            var emplyee = _mapper.Map<Employee>(dto);
            return _employeeRepository.Update(emplyee);
        }

        public bool DeleteEmployee(int id)
        {
            var employee = _employeeRepository.GetByID(id);
            if (employee is null) return false;
            else
            {
                employee.IsDeleted = true;
                return _employeeRepository.Update(employee) > 0 ? true : false;
            }
        }

        
    }
}
