using Microsoft.Extensions.Localization;
using ServiceBus.ApiGateway.Business.Resources;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public class EventBusTopicExceptionFactory : IEventBusTopicExceptionFactory
    {
        private readonly IStringLocalizer<ServicesResource> _stringLocalizer;

        public EventBusTopicExceptionFactory(IStringLocalizer<ServicesResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
        }

        public InvalidDeleteEntityException InvalidEventBusTopicDelete(Guid eventBusTopicId)
        {
            return new InvalidDeleteEntityException(typeof(Customer), eventBusTopicId.ToString());
        }

        public EntityNotFoundException EventBusTopicNotFound(Guid eventBusTopicId)
        {
            return new EntityNotFoundException(_stringLocalizer["EventBusTopicNotFound", eventBusTopicId.ToString()], typeof(EventBusTopic), eventBusTopicId.ToString());
        }

        public InvalidDeleteEntityException InvalidEventBusTopicDelete(string eventBusTopicName, Guid eventBusTopicId)
        {
            return new InvalidDeleteEntityException(_stringLocalizer["UnableToDeleteEventBusTopic", eventBusTopicName], typeof(EventBusTopic), eventBusTopicId.ToString());
        }

        public EntityNotFoundException ModuleApiNotFound(int moduleApiId)
        {
            return new EntityNotFoundException(_stringLocalizer["ModuleApiNotFound", moduleApiId.ToString()], typeof(ModuleApi), moduleApiId.ToString());
        }

        public EntityNotFoundException MediatorNotFound(Guid mediatorId)
        {
            return new EntityNotFoundException(_stringLocalizer["MediatorNotFound", mediatorId.ToString()], typeof(Core.Business.Entities.Mediator), mediatorId.ToString());
        }


        public EntityException DuplicateForInput(EventBusTopic eventBusTopic)
        {
            return new EntityException($"Duplicate EventBusTopic {eventBusTopic.Id}", _stringLocalizer["DuplicateValue", $"(Name = {eventBusTopic?.Name})"], typeof(EventBusTopic));
        }


        public EntityException DuplicateForInput(EventBusTopicModuleApi eventBusTopicModuleApi)
        {
            return new EntityException($"Duplicate EventBusTopicModuleApi {eventBusTopicModuleApi.Id}", _stringLocalizer["DuplicateValue", $"(Id = {eventBusTopicModuleApi.Id})"], typeof(EventBusTopicModuleApi));
        }

        public EntityNotFoundException EventBusTopicModuleApiNotFound(Guid eventBusTopicModuleApiId)
        {
            return new EntityNotFoundException(_stringLocalizer["EventBusTopicModuleApiNotFound", eventBusTopicModuleApiId.ToString()], typeof(EventBusTopicModuleApi), eventBusTopicModuleApiId.ToString());
        }

    }
}