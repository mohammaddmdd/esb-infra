using AutoMapper;
using BTM.Domain.PayaTransactions;
using ServiceBus.ApiGateway.BTS.Contracts.PayaTransactions;

namespace ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper.profiles
{
    public class PayaTransactionMappingProfile : Profile
    {
        public PayaTransactionMappingProfile()
        {
            CreateMap<PayaTransaction, PayaTransactionDTO>();
        }
    }
}
