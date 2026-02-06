using AutoMapper;
using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;

namespace ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper.profiles
{
    public class TransactionsMappingProfile : Profile
    {
        public TransactionsMappingProfile()
        {
            CreateMap<Transaction, TransactionDTO>();
        }
    }
}
