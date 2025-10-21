using Demo.BLL.DTOs.DepartmentDtos;
using Demo.BLL.Factroirs;
using Demo.BLL.Services.Interfaces;
using Demo.DAL.Models;
using Demo.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Services.Classes
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        //Get All Departments
        public IEnumerable<DepartmentDto> GetAllDepartmens()
        {
            var depts = _unitOfWork.DepartmentRepository.GetAll();
            var departmentToReturn = depts.Select(d => d.ToDepartmentDto()); //Extension Method
            return departmentToReturn;
        }

        //Get By Id
        public DepartmentDetailsDto? GetDepartmentById(int id)
        {
            var dept = _unitOfWork.DepartmentRepository.GetByID(id);


            //if (dept is null) return null;
            //else
            //{
            //    var deptToReturn = new DepartmentDetailsDto()
            //    {
            //        Id=dept.Id,
            //        Code = dept.Code,
            //        Name = dept.Name,
            //        CreatedBy = dept.CreatedBy,
            //        LastModifiedBy = dept.LastModifiedBy,
            //        DateOfCreation= DateOnly.FromDateTime(dept.CreatedOn),
            //        LastModifiedOn = DateOnly.FromDateTime(dept.LastModifiedOn)
            //    };
            //    return deptToReturn;

            //}


            //Manaual Mapping
            //-Constructor Mapping
            //-Extention Method

            //Auto Mapper

            //return dept is null ? null : new DepartmentDetailsDto()
            //{
            //    Id = dept.Id,
            //    Code = dept.Code,
            //    Name = dept.Name,
            //    CreatedBy = dept.CreatedBy,
            //    LastModifiedBy = dept.LastModifiedBy,
            //    DateOfCreation = DateOnly.FromDateTime(dept.CreatedOn),
            //    LastModifiedOn = DateOnly.FromDateTime(dept.LastModifiedOn)
            //};

            //return dept is null ? null : new DepartmentDetailsDto(dept); //Constructor Mapping
            return dept is null ? null : dept.ToDepartmentDetailsDto(); //Extension Method Mapping



        }


        public int AddDepartment(CreatedDepartmentDto departmentDto)
        {

            _unitOfWork.DepartmentRepository.Add(departmentDto.ToEntity());
            return _unitOfWork.SaveChanges();

        }

        public int UpdateDepartment(UpdateDepartmentDto departmentDto)
        {

            _unitOfWork.DepartmentRepository.Update(departmentDto.ToEntity());
            return _unitOfWork.SaveChanges();
        }

        public bool DeleteDepartment(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetByID(id);
            if (department is null) return false;
            else
            {
                _unitOfWork.DepartmentRepository.Remove(department);


                return _unitOfWork.SaveChanges() > 0 ? true : false;
            }
        }
    }
}
