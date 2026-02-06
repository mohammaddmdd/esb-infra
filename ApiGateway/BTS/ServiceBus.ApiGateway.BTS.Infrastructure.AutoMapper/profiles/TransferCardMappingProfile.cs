using AutoMapper;
using BTM.Domain.TransferCards;
using ServiceBus.ApiGateway.BTS.ApplicationService.TransferCards;
using ServiceBus.ApiGateway.BTS.Contracts.TransferCardToCards;

namespace ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper.profiles
{
    public class TransferCardMappingProfile : Profile
    {
        public TransferCardMappingProfile()
        {
             CreateMap<TransferCardTransaction, TransferCardDTO>()
                .ForMember(destination => destination.DataKind, memberConfig => memberConfig.MapFrom(source => source.TransactionType));
        }
    }
}
