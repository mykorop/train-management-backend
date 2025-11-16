using AutoMapper;
using TrainComponentManagement.Application.DTOs;
using TrainComponentManagement.Domain.Entities;

namespace TrainComponentManagement.Application.Mappings;

public class ComponentMappingProfile : Profile
{
    public ComponentMappingProfile()
    {
        CreateMap<Component, ComponentDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.UniqueNumber, opt => opt.MapFrom(src => src.UniqueNumber))
            .ForMember(dest => dest.CanAssignQuantity, opt => opt.MapFrom(src => src.CanAssignQuantity))
            .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => src.UpdatedAt));
            
        CreateMap<CreateComponentDto, Component>()
            .ConstructUsing(dto => new Component(dto.Name, dto.UniqueNumber, dto.CanAssignQuantity));
    }
}


