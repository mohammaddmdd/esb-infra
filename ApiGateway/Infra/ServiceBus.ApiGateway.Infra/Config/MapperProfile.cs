using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System.Linq;

namespace ServiceBus.ApiGateway.Infra.Config
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<Subscription, SubscriptionModel>();
            CreateMap<SubscriptionEndpoint, SubscriptionEndPointModel>();
            CreateMap<SubscriptionIpLimitation, SubscriptionIpLimitationModel>();
            CreateMap<SubscriptionApi, SubscriptionApiModel>();
            CreateMap<SubscriptionApiRule, SubscriptionApiRuleModel>();
            CreateMap<Module, ModuleModel>();
            CreateMap<ModuleApi, ModuleApiModel>();
            CreateMap<ModuleEndPoint, ModuleEndPointModel>();
            CreateMap<ArdPaymentInvoice, ArdPaymentInvoiceModel>().ReverseMap();
            CreateMap<ClientIp, ClientIpModel>().ReverseMap();
            CreateMap<Client, ClientModel>()
                .ForMember(dest => dest.CIFNickname, opt => opt.MapFrom(src => src.CIFAuthNickname))
                .ForMember(dest => dest.CIFPassword, opt => opt.MapFrom(src => src.CIFAuthPassword))
                .ForMember(dest => dest.MobileNumber, opt => opt.MapFrom(src => src.MobileNumber))
                .ForMember(dest => dest.CIFStaticPassword, opt => opt.MapFrom(src => src.CIFStaticPassword))
                .ForMember(dest => dest.StaticValues,opt => opt.MapFrom(src => src.StaticValues))
                .ForMember(dest => dest.OrganizationCodes, opt => opt.MapFrom(src => src.OrganizationCode.SplitString(",").ToList()))
                .ForMember(dest => dest.Ips, opt => opt.MapFrom(src=> src.ClientIps.Select(ip=> ip.IpAddress).ToList()))
                .ForMember(dest => dest.AccountNumbers, opt => opt.MapFrom(src => src.ClientAccounts))
                .ForMember(dest => dest.Enabled, opt => opt.MapFrom(src => src.Enabled))
                .ForMember(dest => dest.EnabledCustomer, opt => opt.MapFrom(src => src.Customer.Enabled))
                .ForMember(dest => dest.ClientIps, opt => opt.MapFrom(src => src.ClientIps));
            CreateMap<StaticValue, StaticValueModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value));
            CreateMap<ClientAccount, ClientAccountModel>()
                .ForMember(dest => dest.AccountNo, opt => opt.MapFrom(src => src.AccountNo));
            CreateMap<ArdPaymentInvoiceModel, ArdTransaction>();
        }
    }

}
