using AutoMapper;
using Demo.BLL.DTOs.EmployeeDtos;
using Demo.DAL.Models.EmployeeModel;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Mapping_Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            //CreateMap<Employee, EmployeeDto>();//From Employee To EmployeeDto
            //CreateMap<EmployeeDto, Employee>();//From EmployeeDto to Employee

            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.EmpGender, Options => Options.MapFrom(src => src.Gender))
                .ForMember(dest => dest.EmpType, Options => Options.MapFrom(src => src.EmployeeType))
                .ForMember(dest => dest.Department, Options => Options.MapFrom(src => src.Department != null ? src.Department.Name : null))
                .ReverseMap();
                
                
                
                
                
                //.ReverseMap();//From Employee to EmployeeDto

            CreateMap<Employee, EmployeeDetailsDto>()
                .ForMember(dest => dest.Gender , Options => Options.MapFrom(src => src.Gender))
                .ForMember(dest => dest.EmployeeType , Options => Options.MapFrom(src => src.EmployeeType))
                .ForMember(dest => dest.HiringDate , Options => Options.MapFrom(src => DateOnly.FromDateTime(src.HiringDate)))
                .ForMember(dest => dest.Department, Options => Options.MapFrom(src => src.Department != null ? src.Department.Name : null))

                .ReverseMap();


            CreateMap<CreatedEmployeeDto, Employee>()
                .ForMember(dest => dest.HiringDate, Options => Options.MapFrom(src => src.HiringDate.ToDateTime(new TimeOnly())))
                //.ForMember(dest => dest.ImageName, Options => Options.MapFrom(src => src.HiringDate.ToDateTime(new TimeOnly())))
                .ReverseMap();


            CreateMap<UpdatedEmployeeDto, Employee>()
                .ForMember(dest => dest.HiringDate, Options => Options.MapFrom(src => src.HiringDate.ToDateTime(new TimeOnly())))
                .ReverseMap();

        }
    }
}
