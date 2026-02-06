using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApiPrices.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApiPrices.Model;

namespace ServiceBus.Dashboard.Api.Feature.SubscriptionApiPrices
{
    public class SubscriptionApiPricesMapperProfile : Profile
    {
        public SubscriptionApiPricesMapperProfile()
        {
            CreateMap<UpdateSubscriptionApiPriceCommand, SubscriptionApiPriceUpdateModel>()
                .ForMember(dest => dest.FromDate, opt => opt.MapFrom(src => src.FromDate))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price));

            CreateMap<CreateSubscriptionApiPriceCommand, SubscriptionApiPriceAddModel>()
                .ForMember(dest => dest.SubscriptionApiId, opt => opt.MapFrom(src => src.SubscriptionApiId))
                .ForMember(dest => dest.FromDate, opt => opt.MapFrom(src => src.FromDate))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price));

            CreateMap<SubscriptionApiPrice, SubscriptionApiPriceDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.FromDate, opt => opt.MapFrom(src => src.FromDate))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price));
        }
    }
}
