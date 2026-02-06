using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Swagger.Models;

namespace ServiceBus.Dashboard.Api.Feature.Swagger
{
    public class SwaggerMapperProfile : Profile
    {
        public SwaggerMapperProfile()
        {
            CreateMap<StaticHeader, StaticHeaderDTO>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.OutgoingName, opt => opt.MapFrom(src => src.OutgoingName))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value));
        }
    }
}
