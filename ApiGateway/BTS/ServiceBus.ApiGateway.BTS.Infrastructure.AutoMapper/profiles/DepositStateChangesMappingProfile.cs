using AutoMapper;
using BTM.Domain.DepositStateChangesTransactions;
using ServiceBus.ApiGateway.BTS.Contracts.DepositStateChangesTransactions;

namespace ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper.profiles
{
    public class DepositStateChangesMappingProfile : Profile
    {
        public DepositStateChangesMappingProfile()
        {
            CreateMap<DepositStateChangesTransaction, DepositStateChangesTransactionDTO>();
        }
    }
}
