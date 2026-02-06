using AutoMapper;
using BTM.Domain.ArdPayments.Entities;
using ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.DTOs;

namespace ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper.profiles
{
    public class ArdPaymentInvoiceItemMappingProfile : Profile
    {
        public ArdPaymentInvoiceItemMappingProfile()
        {
            CreateMap<ArdPaymentInvoiceItem, ArdPaymentInvoiceItemDTO>();
        }
    }
}
