using AutoMapper;
using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models;

namespace ServiceBus.Dashboard.Api.Feature.Contradictions
{
    public class ContradictionsMapperProfile : Profile
    {
        public ContradictionsMapperProfile()
        {
            CreateMap<Transaction, TransactionDto>();
        }
    }
}
