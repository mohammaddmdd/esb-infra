using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Invoice.Models;
using Entities = ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.Dashboard.Api.Feature.Invoice
{
    public class InvoicesMapperProfile : Profile
    {
        public InvoicesMapperProfile()
        {
            CreateMap<Entities.Invoice, InvoiceDTO>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.FromDate, opt => opt.MapFrom(src => src.FromDate))
                .ForMember(dest => dest.ToDate, opt => opt.MapFrom(src => src.ToDate))
                .ForMember(dest => dest.InvoiceState, opt => opt.MapFrom(src => src.InvoiceState))
                .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.DiscountPercentage))
                .ForMember(dest => dest.AgreedCost, opt => opt.MapFrom(src => src.AgreedCost))
                .ForMember(dest => dest.TotalCost, opt => opt.MapFrom(src => src.TotalCost))
                .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.Name))
                .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Client.Customer.Name))
                .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.Client.CustomerId));

            CreateMap<InvoiceModel, InvoiceDTO>()
               .ForMember(dest => dest.ClientId, opt => opt.MapFrom(src => src.ClientId))
               .ForMember(dest => dest.FromDate, opt => opt.MapFrom(src => src.FromDate))
               .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.InvoiceId))
               .ForMember(dest => dest.ToDate, opt => opt.MapFrom(src => src.ToDate))
               .ForMember(dest => dest.InvoiceState, opt => opt.MapFrom(src => src.State))
               .ForMember(dest => dest.TotalCost, opt => opt.MapFrom(src => src.TotalCost))
               .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.ClientName))
               .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.CustomerName))
               .ForMember(dest => dest.CustomerId, opt => opt.MapFrom(src => src.CustomerId))
               .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.Discount))
               .ForMember(dest => dest.AgreedCost, opt => opt.MapFrom(src => src.AgreedCost))
               .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<InvoiceItemModel, InvoiceItemDTO>()
                .ForMember(dest => dest.ApiName, opt => opt.MapFrom(src => src.ApiName))
                .ForMember(dest => dest.ModuleApiId, opt => opt.MapFrom(src => src.ModuleApiId))
                .ForMember(dest => dest.ModuleId, opt => opt.MapFrom(src => src.ModuleId))
                .ForMember(dest => dest.ModuleName, opt => opt.MapFrom(src => src.ModuleName))
                .ForMember(dest => dest.SubscriptionApiId, opt => opt.MapFrom(src => src.SubscriptionApiId))
                .ForMember(dest => dest.Prices, opt => opt.MapFrom(src => src.Prices));

            CreateMap<InvoiceItemPricesModel, InvoiceItemPricesDTO>()
                .ForMember(dest => dest.Count, opt => opt.MapFrom(src => src.Count))
                .ForMember(dest => dest.FromDate, opt => opt.MapFrom(src => src.FromDate))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.ToDate, opt => opt.MapFrom(src => src.ToDate));
        }
    }
}