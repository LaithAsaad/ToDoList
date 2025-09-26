using AutoMapper;
using Domain_Entities_Layer.Models;
using Service_Layer.Data_Transfer_Objects;
using Task = Domain_Entities_Layer.Models.Task;
namespace Service_Layer.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role ?? "Guest"))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Password, opt => opt.Ignore());

           
            CreateMap<UpdateDto, User>()
                .ForMember(dest => dest.Password, opt => opt.Ignore());

           
            CreateMap<CreateTaskDto, Task>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => false));

            CreateMap<UpdateTaskDto, Task>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

            CreateMap<CompleteTaskDto, Task>()
                .ForMember(dest => dest.CompletedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

            CreateMap<CategoryDto, Category>();
        }
    }
}
