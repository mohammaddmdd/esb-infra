using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Throttles.Model;


namespace ServiceBus.Dashboard.Feature.Throttles
{
    public class ThrottlesMapperProfile : Profile
    {
        public ThrottlesMapperProfile()
        {

            CreateMap<ThrottleDto, Throttle>()
                .ForMember(dest => dest.DateTime, opt => opt.MapFrom(src => src.DateTime))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Guid))
                .ReverseMap();
        }
    }
}