using AutoMapper;
using BTM.Domain.AsyncRequests;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Command.DTOs;

namespace ServiceBus.ApiGateway.BTS.Infrastructure.AutoMapper.profiles
{
    public class AsyncRequestMappingProfile : Profile
    {
        public AsyncRequestMappingProfile()
        {
            CreateMap<AsyncRequest, AsyncRequestDTO>();
        }
    }
}