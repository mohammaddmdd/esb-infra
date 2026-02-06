using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.CircuitBreaker.Models;


namespace ServiceBus.Dashboard.Feature.Throttles
{
    public class CircuitBreakerMapperProfile : Profile
    {
        public CircuitBreakerMapperProfile()
        {

            CreateMap<CircuitbreakeStateChangeHistoryDto, CircuitbreakeStateChangeHistory>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ReverseMap();

            CreateMap<CurrentCircuitBreakerStateDto, CurrentCircuitBreakerState>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ReverseMap();
        }
    }
}