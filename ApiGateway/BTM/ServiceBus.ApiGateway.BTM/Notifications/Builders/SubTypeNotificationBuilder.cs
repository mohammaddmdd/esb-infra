using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.BTM.Notifications.Jobs;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using Spring.Messaging.Nms.Core;
using System;

namespace ServiceBus.ApiGateway.BTM.Notifications.Builders
{
    public interface INotificationMessageStep
    {
        IListenerStep WithNotificationMessage<T>() where T : SendNotificationMessage;
    }

    public interface IListenerStep
    {
        IHandlerStep WithListener<T, TNotificationMessage>() where T : ListenerWithAcknowlegConfig<T, TNotificationMessage>
                                                             where TNotificationMessage : SendNotificationMessage;

    }

    public interface IHandlerStep
    {
        IQueueNameStep WithHandler<T, TNotificationMessage>() where T : NotificationHandler<TNotificationMessage>
                                                              where TNotificationMessage : SendNotificationMessage;
    }

    public interface IQueueNameStep
    {
        ICreateExecuterZone WithQueueName(ActiveMqQueueName queueName);
    }

    public interface ICreateExecuterZone
    {
        IQueueCreationStep CreateExecuterZone();
    }
    public interface IQueueCreationStep
    {
        IBootstrapper CreateQueue();
    }

    public interface IBootstrapper
    {
        void Build(NotificationKind notificationKind);
    }

    public class SubTypeNotificationBuilder : INotificationMessageStep, IListenerStep, IHandlerStep, IQueueNameStep,
                                               ICreateExecuterZone, IQueueCreationStep, IBootstrapper
    {
        private readonly INotificationTypeMapper _mapper;
        private readonly IServiceCollection _services;
        private ActiveMqQueueName _queueName;
        private Type _listener;
        private SubNotificationContainer _container;

        private SubTypeNotificationBuilder(IServiceCollection services, INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            _services = services;
            _mapper = mapper;
            _container = container;
        }

        public static INotificationMessageStep Builder(IServiceCollection services, INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            return new SubTypeNotificationBuilder(services, mapper, container);
        }

        public IListenerStep WithNotificationMessage<T>() where T : SendNotificationMessage
        {
            return this;
        }

        public IHandlerStep WithListener<TListener, TNotificationMessage>() where TListener : ListenerWithAcknowlegConfig<TListener, TNotificationMessage>
                                                                             where TNotificationMessage : SendNotificationMessage
        {
            _services.AddSingleton<TListener>();
            _listener = typeof(TListener);
            return this;
        }

        public IQueueNameStep WithHandler<THandler, TNotificationMessage>() where THandler : NotificationHandler<TNotificationMessage>
                                                                           where TNotificationMessage : SendNotificationMessage
        {
            _services.AddScoped(typeof(IScopeLifeCycleMessageHandler<TNotificationMessage>), typeof(THandler));
            return this;
        }

        public ICreateExecuterZone WithQueueName(ActiveMqQueueName queueName)
        {
            _queueName = queueName;
            return this;
        }

        public IQueueCreationStep CreateExecuterZone()
        {
            QueueExecutorZoneManager.AddQueueExecuter(_queueName.ToString());
            return this;
        }

        public IBootstrapper CreateQueue()
        {
            _container.AddSubTypeNotification(_queueName, _listener);
            return this;
        }

        public void Build(NotificationKind notificationKind)
        {
            _mapper.Map(_queueName, notificationKind);
        }

    }
}
