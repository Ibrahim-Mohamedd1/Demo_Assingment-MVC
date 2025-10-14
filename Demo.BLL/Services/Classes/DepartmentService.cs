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
    public class DepartmentService(IDepartmentRepository _departmentRepository) : IDepartmentService
    {
        //Get All Departments
        public IEnumerable<DepartmentDto> GetAllDepartmens()
        {
            var depts = _departmentRepository.GetAll();
            var departmentToReturn = depts.Select(d => d.ToDepartmentDto()); //Extension Method
            return departmentToReturn;
        }

        //Get By Id
        public DepartmentDetailsDto? GetDepartmentById(int id)
        {
            var dept = _departmentRepository.GetByID(id);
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
            var entity = departmentDto.ToEntity();
            return _departmentRepository.Add(entity);

        }

        public int UpdateDepartment(UpdateDepartmentDto departmentDto)
        {
            var entity = departmentDto.ToEntity();
            return _departmentRepository.Update(entity);
        }

        public bool DeleteDepartment(int id)
        {
            var department = _departmentRepository.GetByID(id);
            if (department is null) return false;
            else
            {
                var res = _departmentRepository.Remove(department);


                return res > 0 ? true : false;
            }
        }
    }
}
