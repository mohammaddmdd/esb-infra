using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
    public interface IEventBusTopicService
    {
        Task<List<EventBusTopic>> GetEventBusTopicsAsync();
        Task AddEventBusTopicAsync(EventBusTopic eventBusTopic);
        Task<EventBusTopic> UpdateEventBusTopicAsync(EventBusTopic eventBusTopic);
        Task DeleteEventBusTopicAsync(Guid eventBusTopicId);
        Task<EventBusTopic> GetEventBusTopicAsync(Guid eventBusTopicId);
        Task<List<EventBusTopicModuleApi>> GetEventBusTopicModuleApisAsync(Guid eventBusTopicId);
        Task<EventBusTopicModuleApi> AddEventBusTopicModuleApiAsync(EventBusTopicModuleApiCreateModel eventBusTopicModuleApiCreateModel);
        Task DeleteEventBusTopicModuleApiAsync(Guid eventBusTopicModuleApiId);
        Task<EventBusTopicModuleApi> GetEventBusTopicModuleApiAsync(Guid eventBusTopicModuleApiId);
        Task<EventBusTopicModuleApi> UpdateEventBusTopicModuleApiAsync(EventBusTopicModuleApi eventBusTopicModuleApi);

    }
}