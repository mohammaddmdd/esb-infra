using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface IEventBusTopicExceptionFactory
    {
        InvalidDeleteEntityException InvalidEventBusTopicDelete(Guid eventBusTopicId);
        EntityNotFoundException EventBusTopicNotFound(Guid eventBusTopicId);
        EntityException DuplicateForInput(EventBusTopic eventBusTopic);
        EntityException DuplicateForInput(EventBusTopicModuleApi eventBusTopicModuleApi);
        EntityNotFoundException EventBusTopicModuleApiNotFound(Guid eventBusTopicModuleApiId);
        EntityNotFoundException ModuleApiNotFound(int moduleApiId);
        EntityNotFoundException MediatorNotFound(Guid MediatorId);
        InvalidDeleteEntityException InvalidEventBusTopicDelete(string eventBusTopicName, Guid eventBusTopicId);

    }
}