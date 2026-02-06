using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public interface INotificationTypeMapper
    {
        void Map(ActiveMqQueueName queueName, NotificationKind notificationKind);
    }

    public interface INotificationTypeQueueFinder
    {
         ActiveMqQueueName GetQueueName(NotificationKind notificationKind);
    }

    public class NotificationTypeMapper : INotificationTypeMapper, INotificationTypeQueueFinder 
    {
        private readonly Dictionary<NotificationKind, ActiveMqQueueName> _mapper = new Dictionary<NotificationKind, ActiveMqQueueName>();
        private readonly ILogger<NotificationTypeMapper> _logger;

        public NotificationTypeMapper(ILogger<NotificationTypeMapper> logger)
        {
            _logger = logger;
        }

        public ActiveMqQueueName GetQueueName(NotificationKind notificationKind) 
        {
            if(_mapper.ContainsKey(notificationKind))
                return _mapper[notificationKind];

            throw new Exception($"queue name for notificationKind: {notificationKind} not found!");
        }
        
        public void Map(ActiveMqQueueName queueName, NotificationKind notificationKind) 
        {
            if (_mapper.ContainsKey(notificationKind)) return;

            _mapper.Add(notificationKind, queueName );
        }

    }

}
