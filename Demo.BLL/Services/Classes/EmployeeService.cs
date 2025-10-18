using AutoMapper;
using Azure;
using Demo.BLL.DTOs.DepartmentDtos;
using Demo.BLL.DTOs.EmployeeDtos;
using Demo.BLL.Services.AttachmentServices;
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
    public class EmployeeService(IUnitOfWork unitOfWork , IMapper _mapper , IAttachmentService _attachmentService) : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName, bool withTracking = false)
        {
            //var employees = _unitOfWork.EmployeeRepository.GetAll(e => e.Name.ToLower().Contains(EmployeeSearchName.ToLower()));
            //return _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees); 



            IEnumerable<Employee> employees;

            if (string.IsNullOrWhiteSpace(EmployeeSearchName))
                employees = unitOfWork.EmployeeRepository.GetAll();
            else
                employees = unitOfWork.EmployeeRepository.GetAll(e => e.Name.ToLower().Contains(EmployeeSearchName.ToLower()));

            return _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees); 


            //var employees = _unitOfWork.EmployeeRepository.GetAll(e => new EmployeeDto()
            //{
            //    Id = e.Id,
            //    Name = e.Name,
            //    Salary = e.Salary,
            //    Age = e.Age
            //}).Where(e=>e.Age > 25);

            //return employees;
            #region IEnumerable
            //var res = _unitOfWork.EmployeeRepository.GetIEnumerable()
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
            // var res = _unitOfWork.EmployeeRepository.GetIQueryable()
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
            var employee = unitOfWork.EmployeeRepository.GetByID(id);

            return employee is null ? null : _mapper.Map<EmployeeDetailsDto>(employee);



        }

        public int AddEmployee(CreatedEmployeeDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);


            if(dto.Image is not null)
            employee.ImageName = _attachmentService.Upload(dto.Image, "Image");

             _unitOfWork.EmployeeRepository.Add(employee);


            return _unitOfWork.SaveChanges();
        }
        public int UpdateEmployee(UpdatedEmployeeDto dto)
        {
            var employee = _mapper.Map<Employee>(dto);
             _unitOfWork.EmployeeRepository.Update(employee);
             return _unitOfWork.SaveChanges();
        }

        public bool DeleteEmployee(int id)
        {
            var employee = unitOfWork.EmployeeRepository.GetByID(id);
            if (employee is null) return false;
            else
            {
                employee.IsDeleted = true;
                _unitOfWork.EmployeeRepository.Update(employee);
                return  _unitOfWork.SaveChanges() > 0 ? true : false;
            }
        }

        
    }
}
