

using AutoMapper;
using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Entities;

namespace LeaveManagementSystem.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateLeaveRequestDto, LeaveRequest>();
        CreateMap<LeaveRequest, LeaveRequestDto>();
        CreateMap<UpdateLeaveRequestDto, LeaveRequest>().ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<Approval, ApprovalDto>()
            .ForMember(dest => dest.LevelName, opt => opt.MapFrom(src => src.Level.Name));
    }
}