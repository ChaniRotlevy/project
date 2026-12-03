using AutoMapper;
using DTO;
using Entities;

namespace BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<UserDto, User>();

            CreateMap<Service, ServiceDto>();

            CreateMap<Staff, StaffDto>();

            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.Status,
                           opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
