using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.QueueExecutorZone.Models;

namespace ServiceBus.Dashboard.Api.Feature.QueueExecutorZone
{
    public class QueueExecutorZoneMapperProfile : Profile
    {
        public QueueExecutorZoneMapperProfile()
        {
            CreateMap<ExecutorZone, QueueExecutorZoneDto>();
        }
    }
}
