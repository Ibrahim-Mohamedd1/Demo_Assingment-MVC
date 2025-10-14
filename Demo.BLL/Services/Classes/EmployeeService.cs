using AutoMapper;
using Azure;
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

            //var employees = _employeeRepository.GetAll(e => new EmployeeDto()
            //{
            //    Id = e.Id,
            //    Name = e.Name,
            //    Salary = e.Salary,
            //    Age = e.Age
            //}).Where(e=>e.Age > 25);

            //return employees;


            #region IEnumerable
            //var res = _employeeRepository.GetIEnumerable()
            //                                .Where(e => e.IsDeleted == false)
            //                                .Select(e => new EmployeeDto()
            //                                {
            //                                    Id = e.Id,
            //                                    Name = e.Name,
            //                                    Age = e.Age,
            //                                });

            ////Selecr *
            ////From Employee as [e]

            //return res.ToList(); 
            #endregion

            #region IQueryable
            // var res = _employeeRepository.GetIQueryable()
            //                              .Where(e => e.IsDeleted == false)
            //                              .Select(e => new EmployeeDto()
            //                              {
            //                                  Id = e.Id,
            //                                  Name = e.Name,
            //                                  Age = e.Age,
            //                              });

            ////SELECT[e].[Id], [e].[Name], [e].[Age]
            ////FROM[Employees] AS[e]
            ////WHERE[e].[IsDeleted] = CAST(0 AS bit)

            // return res.ToList(); 
            #endregion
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
