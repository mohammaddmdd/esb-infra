using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class EventBusTopicService : IEventBusTopicService
    {
        private readonly BaseContext context;
        private readonly IDashboardCacheService cacheService;
        private readonly IEventBusTopicExceptionFactory eventBusTopicExceptionFactory;
        private readonly IOAuthService oAuthService;
        private readonly ILogger _logger;

        public EventBusTopicService(BaseContext context, IDashboardCacheService cacheService,
            IEventBusTopicExceptionFactory eventBusTopicExceptionFactory,
            IOAuthService oAuthService,
            ILogger<EventBusTopicService> logger)
        {
            this.context = context;
            this.cacheService = cacheService;
            this.eventBusTopicExceptionFactory = eventBusTopicExceptionFactory;
            this.oAuthService = oAuthService;
            _logger = logger;
        }

        public async Task<List<EventBusTopic>> GetEventBusTopicsAsync()
        {
            _logger.LogInformation("Starting GetEventBusTopicsAsync");
            return await context
                .EventBusTopics
                .ToListAsync();
        }

        public async Task AddEventBusTopicAsync(EventBusTopic eventBusTopic)
        {
            _logger.LogInformation($"Starting AddEventBusTopicAsync.eventBusTopic : {eventBusTopic?.ToSafeJson()} ");

            try
            {
                var prevRecord = await context.EventBusTopics
                    .FirstOrDefaultAsync(s => s.Name == eventBusTopic.Name);

                if (prevRecord != null)
                {
                    _logger.LogWarning("Duplicate EventBusTopic detected: Name: {Name}", eventBusTopic?.Name);
                    throw eventBusTopicExceptionFactory.DuplicateForInput(prevRecord);
                }
                eventBusTopic.LastModifyDate = DateTime.Now;

                context.EventBusTopics.Add(eventBusTopic);
                await context.SaveChangesAsync();
                _logger.LogInformation("EventBusTopic added successfully: Id: {Id}, Name: {Name}", eventBusTopic.Id, eventBusTopic.Name);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding EventBusTopic: Name: {Name}", eventBusTopic?.Name);
                throw;
            }
        }

        public async Task DeleteEventBusTopicAsync(Guid eventBusTopicId)
        {
            _logger.LogInformation("Starting DeleteEventBusTopicAsync: eventBusTopicId: {EventBusTopicId}", eventBusTopicId);

            EventBusTopic eventBusTopic = await GetEventBusTopicAsync(eventBusTopicId);

            if (eventBusTopic == null)
            {
                _logger.LogWarning("EventBusTopic not found for deletion: eventBusTopicId: {EventBusTopicId}", eventBusTopicId);
                throw eventBusTopicExceptionFactory.EventBusTopicNotFound(eventBusTopicId);
            }

            _logger.LogInformation($"EventBusTopic found for deletion: eventBusTopic: {eventBusTopic.ToSafeJson()}");

            var eventBusTopicModuleApis = await GetEventBusTopicModuleApisAsync(eventBusTopicId);

            if (eventBusTopicModuleApis.Count > 0)
            {
                _logger.LogWarning("Cannot delete EventBusTopic with existing ModuleApis: eventBusTopicId: {EventBusTopicId}, ModuleApisCount: {Count}",
                    eventBusTopicId, eventBusTopicModuleApis.Count);
                throw eventBusTopicExceptionFactory.InvalidEventBusTopicDelete(eventBusTopic.Name, eventBusTopicId);
            }

            context.EventBusTopics.Remove(eventBusTopic);

            var resultDeleted = await context.SaveChangesAsync() > 0;
            _logger.LogInformation("EventBusTopic deleted: eventBusTopicId: {EventBusTopicId}, Result: {Result}", eventBusTopicId, resultDeleted);

            //if (resultDeleted)
            //    await cacheService.RemoveEventBusTopicAsync(eventBusTopic.UserName, eventBusTopic.Ip, eventBusTopic.GateType);

        }

        public async Task<EventBusTopic> GetEventBusTopicAsync(Guid eventBusTopicId)
        {
            _logger.LogInformation("Starting GetEventBusTopicAsync: eventBusTopicId: {EventBusTopicId}", eventBusTopicId);

            EventBusTopic eventBusTopic = await context.EventBusTopics
                .FirstOrDefaultAsync(c => c.Id == eventBusTopicId);

            if (eventBusTopic == null)
            {
                _logger.LogWarning("EventBusTopic not found: eventBusTopicId: {EventBusTopicId}", eventBusTopicId);
                throw eventBusTopicExceptionFactory.EventBusTopicNotFound(eventBusTopicId);
            }

            _logger.LogInformation($"EventBusTopic found: eventBusTopic : {eventBusTopic.ToSafeJson()}");
            return eventBusTopic;
        }

        public async Task<EventBusTopic> UpdateEventBusTopicAsync(EventBusTopic eventBusTopic)
        {
            _logger.LogInformation($"Starting UpdateEventBusTopicAsync. eventBusTopic : {eventBusTopic?.ToSafeJson()}");

            EventBusTopic _eventBusTopic = await context.EventBusTopics.FirstOrDefaultAsync(c => c.Id == eventBusTopic.Id);

            if (_eventBusTopic == null)
            {
                _logger.LogWarning("EventBusTopic not found for update: Id: {Id}", eventBusTopic?.Id);
                throw eventBusTopicExceptionFactory.EventBusTopicNotFound(eventBusTopic.Id);
            }

            _logger.LogInformation($"EventBusTopic found for update: eventBusTopic : {_eventBusTopic.ToSafeJson()}");

            var prevRecord = await context.EventBusTopics
                .FirstOrDefaultAsync(s => s.Id != eventBusTopic.Id &&
                                     s.Name == eventBusTopic.Name);

            if (prevRecord != null)
            {
                _logger.LogWarning("Duplicate EventBusTopic Name detected during update: Name: {Name}", eventBusTopic.Name);
                throw eventBusTopicExceptionFactory.DuplicateForInput(prevRecord);
            }


            _eventBusTopic.Name = eventBusTopic.Name;
            _eventBusTopic.Address = eventBusTopic.Address;
            _eventBusTopic.LastModifyDate = DateTime.Now;
            _eventBusTopic.UserName = eventBusTopic.UserName;
            _eventBusTopic.Password = eventBusTopic.Password;

            var resultUpdated = await context.SaveChangesAsync() > 0;
            _logger.LogInformation("EventBusTopic updated: Id: {Id}, Result: {Result}", eventBusTopic.Id, resultUpdated);

            //if (resultUpdated)
            //    await cacheService.RemoveEventBusTopicAsync(_eventBusTopic.UserName, _eventBusTopic.Ip, _eventBusTopic.GateType);

            return _eventBusTopic;
        }


        public async Task<EventBusTopicModuleApi> AddEventBusTopicModuleApiAsync(EventBusTopicModuleApiCreateModel eventBusTopicModuleApiCreateModel)
        {
            _logger.LogInformation($"Starting AddEventBusTopicModuleApiAsync. eventBusTopicModuleApiCreateModel : {eventBusTopicModuleApiCreateModel?.ToSafeJson()} ");

            var eventBusTopicModuleApi = new EventBusTopicModuleApi();
            var eventBusTopic = await context.EventBusTopics
                .FirstOrDefaultAsync(s => s.Id == eventBusTopicModuleApiCreateModel.EventBusTopicId);
            if (eventBusTopic == null)
            {
                _logger.LogWarning("EventBusTopic not found: EventBusTopicId: {EventBusTopicId}", eventBusTopicModuleApiCreateModel?.EventBusTopicId);
                throw eventBusTopicExceptionFactory.EventBusTopicNotFound(eventBusTopicModuleApiCreateModel.EventBusTopicId);
            }
            eventBusTopicModuleApi.EventBusTopic = eventBusTopic;


            var moduleApi = await context.ModuleApis
              .FirstOrDefaultAsync(s => s.Id == eventBusTopicModuleApiCreateModel.ModuleApiId);
            if (moduleApi == null)
            {
                _logger.LogWarning("ModuleApi not found: ModuleApiId: {ModuleApiId}", eventBusTopicModuleApiCreateModel?.ModuleApiId);
                throw eventBusTopicExceptionFactory.ModuleApiNotFound(eventBusTopicModuleApiCreateModel.ModuleApiId);
            }

            _logger.LogInformation($"moduleApi found and fetched . moduleApi : {moduleApi.ToSafeJson()}"); ;

            eventBusTopicModuleApi.ModuleApi = moduleApi;


            if (eventBusTopicModuleApiCreateModel.WrapperMediatorId != null && eventBusTopicModuleApiCreateModel.WrapperMediatorId != Guid.Empty)
            {
                var mediator = await context.Mediators
                  .FirstOrDefaultAsync(s => s.Id == eventBusTopicModuleApiCreateModel.WrapperMediatorId);
                if (mediator == null)
                {
                    _logger.LogWarning("Mediator not found: WrapperMediatorId: {WrapperMediatorId}", eventBusTopicModuleApiCreateModel?.WrapperMediatorId);
                    throw eventBusTopicExceptionFactory.MediatorNotFound(eventBusTopicModuleApiCreateModel.WrapperMediatorId);
                }
                eventBusTopicModuleApi.WrapperMediator = mediator;
            }

            var prevRecord = await context.EventBusTopicModuleApis
                .FirstOrDefaultAsync(s => s.EventBusTopic.Id == eventBusTopicModuleApiCreateModel.EventBusTopicId &&
                                          s.ModuleApi.Id == eventBusTopicModuleApiCreateModel.ModuleApiId);
            if (prevRecord != null)
            {
                _logger.LogWarning("Duplicate EventBusTopicModuleApi detected: EventBusTopicId: {EventBusTopicId}, ModuleApiId: {ModuleApiId}",
                    eventBusTopicModuleApiCreateModel?.EventBusTopicId, eventBusTopicModuleApiCreateModel?.ModuleApiId);
                throw eventBusTopicExceptionFactory.DuplicateForInput(prevRecord);
            }
            eventBusTopicModuleApi.IsActive = eventBusTopicModuleApiCreateModel.IsActive;
            eventBusTopicModuleApi.AcknowledgementStrategy = (AcknowledgementStrategy)eventBusTopicModuleApiCreateModel.AcknowledgementStrategy;
            eventBusTopicModuleApi.ProcessStrategy = (ProcessStrategy)eventBusTopicModuleApiCreateModel.ProcessStrategy;
            eventBusTopicModuleApi.MaxConcurrentRequest = eventBusTopicModuleApiCreateModel.MaxConcurrentRequest;
            eventBusTopicModuleApi.IsBatch = eventBusTopicModuleApiCreateModel.IsBatch;
            eventBusTopicModuleApi.MaxBatchTime = eventBusTopicModuleApiCreateModel.MaxBatchTime;
            eventBusTopicModuleApi.MaxBatchCount = eventBusTopicModuleApiCreateModel.MaxBatchCount;
            eventBusTopicModuleApi.GroupId = eventBusTopicModuleApiCreateModel.GroupId;

            context.EventBusTopicModuleApis.Add(eventBusTopicModuleApi);

            eventBusTopic.LastModifyDate = DateTime.Now;
            try
            {
                await context.SaveChangesAsync();
                _logger.LogInformation("EventBusTopicModuleApi added successfully: Id: {Id}, EventBusTopicId: {EventBusTopicId}, ModuleApiId: {ModuleApiId}",
                    eventBusTopicModuleApi.Id, eventBusTopicModuleApiCreateModel.EventBusTopicId, eventBusTopicModuleApiCreateModel.ModuleApiId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding EventBusTopicModuleApi: EventBusTopicId: {EventBusTopicId}, ModuleApiId: {ModuleApiId}",
                    eventBusTopicModuleApiCreateModel?.EventBusTopicId, eventBusTopicModuleApiCreateModel?.ModuleApiId);
                throw;
            }

            return eventBusTopicModuleApi;
        }
        public async Task<EventBusTopicModuleApi> GetEventBusTopicModuleApiAsync(Guid eventBusTopicModuleApiId)
        {
            _logger.LogInformation("Starting GetEventBusTopicModuleApiAsync: eventBusTopicModuleApiId: {EventBusTopicModuleApiId}", eventBusTopicModuleApiId);

            EventBusTopicModuleApi eventBusTopicModuleApi = await context.EventBusTopicModuleApis
                .Include(s => s.EventBusTopic)
                .Include(s => s.ModuleApi)
                .Include(s => s.ModuleApi.Module)
                .FirstOrDefaultAsync(c => c.Id == eventBusTopicModuleApiId);

            if (eventBusTopicModuleApi == null)
            {
                _logger.LogWarning("EventBusTopicModuleApi not found: eventBusTopicModuleApiId: {EventBusTopicModuleApiId}", eventBusTopicModuleApiId);
                throw eventBusTopicExceptionFactory.EventBusTopicModuleApiNotFound(eventBusTopicModuleApiId);
            }

            _logger.LogInformation($"EventBusTopicModuleApi found. eventBusTopicModuleApi : {eventBusTopicModuleApi.ToSafeJson()}");

            return eventBusTopicModuleApi;
        }


        public async Task DeleteEventBusTopicModuleApiAsync(Guid eventBusTopicModuleApiId)
        {
            _logger.LogInformation("Starting DeleteEventBusTopicModuleApiAsync: eventBusTopicModuleApiId: {EventBusTopicModuleApiId}", eventBusTopicModuleApiId);

            EventBusTopicModuleApi eventBusTopicModuleApi = await GetEventBusTopicModuleApiAsync(eventBusTopicModuleApiId);

            if (eventBusTopicModuleApi == null)
            {
                _logger.LogWarning("EventBusTopicModuleApi not found for deletion: eventBusTopicModuleApiId: {EventBusTopicModuleApiId}", eventBusTopicModuleApiId);
                throw eventBusTopicExceptionFactory.EventBusTopicModuleApiNotFound(eventBusTopicModuleApiId);
            }

            _logger.LogInformation($"EventBusTopicModuleApi found for deletion: eventBusTopicModuleApi: {eventBusTopicModuleApi.ToSafeJson()}");

            var eventBusTopic = await context.EventBusTopics
                .FirstOrDefaultAsync(s => s.Id == eventBusTopicModuleApi.EventBusTopic.Id);
            if (eventBusTopic == null)
            {
                _logger.LogWarning("EventBusTopic not found: EventBusTopicId: {EventBusTopicId}", eventBusTopicModuleApi.EventBusTopic?.Id);
                throw eventBusTopicExceptionFactory.EventBusTopicNotFound(eventBusTopicModuleApi.EventBusTopic.Id);
            }

            _logger.LogInformation($"eventBusTopic found : eventBusTopic: {eventBusTopic.ToSafeJson()}");

            context.EventBusTopicModuleApis.Remove(eventBusTopicModuleApi);
            eventBusTopic.LastModifyDate = DateTime.Now;

            var resultDeleted = await context.SaveChangesAsync() > 0;
            _logger.LogInformation("EventBusTopicModuleApi deleted: eventBusTopicModuleApiId: {EventBusTopicModuleApiId}, Result: {Result}",
                eventBusTopicModuleApiId, resultDeleted);

            //if (resultDeleted)
            //    await cacheService.RemoveEventBusTopicAsync(eventBusTopic.UserName, eventBusTopic.Ip, eventBusTopic.GateType);
        }

        public async Task<List<EventBusTopicModuleApi>> GetEventBusTopicModuleApisAsync(Guid eventBusTopicId)
        {
            _logger.LogInformation("Starting GetEventBusTopicModuleApisAsync: eventBusTopicId: {EventBusTopicId}", eventBusTopicId);
            return await context
                .EventBusTopicModuleApis.Where(s => s.EventBusTopic.Id == eventBusTopicId)
                .Include(s => s.EventBusTopic)
                .Include(s => s.ModuleApi)
                .Include(s => s.ModuleApi.Module)
                .Include(s => s.WrapperMediator)
                .ToListAsync();
        }

        public async Task<List<EventBusTopicModuleApi>> GetEventBusTopicModuleApisAsync()
        {
            _logger.LogInformation("Starting GetEventBusTopicModuleApisAsync (all)");
            return await context
                .EventBusTopicModuleApis
                .Include(s => s.EventBusTopic)
                .Include(s => s.ModuleApi)
                .Include(s => s.ModuleApi.Module)
                .ToListAsync();
        }

        public async Task<EventBusTopicModuleApi> UpdateEventBusTopicModuleApiAsync(EventBusTopicModuleApi eventBusTopicModuleApi)
        {
            _logger.LogInformation($"Starting UpdateEventBusTopicModuleApiAsync. eventBusTopicModuleApi : {eventBusTopicModuleApi?.ToSafeJson()}");

            EventBusTopicModuleApi _eventBusTopicModuleApi = await context.EventBusTopicModuleApis
                .Include(s => s.EventBusTopic)
                .FirstOrDefaultAsync(c => c.Id == eventBusTopicModuleApi.Id);

            if (eventBusTopicModuleApi == null)
            {
                _logger.LogWarning("EventBusTopicModuleApi not found for update: Id: {Id}", eventBusTopicModuleApi?.Id);
                throw eventBusTopicExceptionFactory.EventBusTopicModuleApiNotFound(eventBusTopicModuleApi.Id);
            }

            _logger.LogInformation($"EventBusTopicModuleApi found for update: eventBusTopicModuleApi: {_eventBusTopicModuleApi.ToSafeJson()}");

            var eventBusTopic = await context.EventBusTopics
                .FirstOrDefaultAsync(s => s.Id == _eventBusTopicModuleApi.EventBusTopic.Id);
            if (eventBusTopic == null)
            {
                _logger.LogWarning("EventBusTopic not found: EventBusTopicId: {EventBusTopicId}", _eventBusTopicModuleApi.EventBusTopic?.Id);
                throw eventBusTopicExceptionFactory.EventBusTopicNotFound(_eventBusTopicModuleApi.EventBusTopic.Id);
            }

            _logger.LogInformation($"eventBusTopic found : eventBusTopic: {eventBusTopic.ToSafeJson()}");

            _eventBusTopicModuleApi.IsActive = eventBusTopicModuleApi.IsActive;
            _eventBusTopicModuleApi.AcknowledgementStrategy = eventBusTopicModuleApi.AcknowledgementStrategy;
            _eventBusTopicModuleApi.ProcessStrategy = eventBusTopicModuleApi.ProcessStrategy;
            _eventBusTopicModuleApi.MaxConcurrentRequest = eventBusTopicModuleApi.MaxConcurrentRequest;
            _eventBusTopicModuleApi.IsBatch = eventBusTopicModuleApi.IsBatch;
            _eventBusTopicModuleApi.MaxBatchTime = eventBusTopicModuleApi.MaxBatchTime;
            _eventBusTopicModuleApi.MaxBatchCount = eventBusTopicModuleApi.MaxBatchCount;
            _eventBusTopicModuleApi.GroupId = eventBusTopicModuleApi.GroupId;

            eventBusTopic.LastModifyDate = DateTime.Now;
            var resultUpdated = await context.SaveChangesAsync() > 0;
            _logger.LogInformation("EventBusTopicModuleApi updated: Id: {Id}, Result: {Result}", eventBusTopicModuleApi.Id, resultUpdated);

            //if (resultUpdated)
            //    await cacheService.RemoveEventBusTopicAsync(_eventBusTopic.UserName, _eventBusTopic.Ip, _eventBusTopic.GateType);

            return _eventBusTopicModuleApi;
        }



    }
}