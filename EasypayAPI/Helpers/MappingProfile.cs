using AutoMapper;
using EasypayAPI.DTOs;
using EasypayAPI.Models;

namespace EasypayAPI.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User Mappings
            CreateMap<User, LoginResponseDto>();

            // Employee Mappings
            CreateMap<Employee, EmployeeResponseDto>()
                .ForMember(dest => dest.Email,
                    opt => opt.MapFrom(
                        src => src.User!.Email))
                .ForMember(dest => dest.Username,
                    opt => opt.MapFrom(
                        src => src.User!.Username))
                .ForMember(dest => dest.Role,
                    opt => opt.MapFrom(
                        src => src.User!.Role));

            CreateMap<EmployeeCreateDto, Employee>();

            CreateMap<EmployeeUpdateDto, Employee>()
                .ForAllMembers(opts =>
                    opts.Condition((src, dest,
                        srcMember) =>
                        srcMember != null));

            // Payroll Mappings
            CreateMap<Payroll, PayrollResponseDto>()
                .ForMember(dest => dest.EmployeeName,
                    opt => opt.MapFrom(
                        src => src.Employee!.FirstName
                        + " " + src.Employee.LastName))
                .ForMember(dest => dest.Department,
                    opt => opt.MapFrom(
                        src => src.Employee!.Department
                        ?? string.Empty));

            CreateMap<PayrollCreateDto, Payroll>();

            // Leave Mappings
            CreateMap<LeaveRequest, LeaveResponseDto>()
                .ForMember(dest => dest.EmployeeName,
                    opt => opt.MapFrom(
                        src => src.Employee!.FirstName
                        + " " + src.Employee.LastName));

            CreateMap<LeaveCreateDto, LeaveRequest>();

            // TimeSheet Mappings
            CreateMap<TimeSheet, TimesheetResponseDto>()
                .ForMember(dest => dest.EmployeeName,
                    opt => opt.MapFrom(
                        src => src.Employee!.FirstName
                        + " " + src.Employee.LastName));

            CreateMap<TimesheetCreateDto, TimeSheet>();

            // Benefit Mappings
            CreateMap<Benefit, BenefitResponseDto>()
                .ForMember(dest => dest.EmployeeName,
                    opt => opt.MapFrom(
                        src => src.Employee!.FirstName
                        + " " + src.Employee.LastName));

            CreateMap<BenefitCreateDto, Benefit>();
        }
    }
}
