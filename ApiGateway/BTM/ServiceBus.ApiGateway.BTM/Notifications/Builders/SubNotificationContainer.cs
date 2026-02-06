using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTM.Notifications.Builders
{
    public class SubNotificationContainer : ISubNotificationContainer
    {
        public Dictionary<ActiveMqQueueName, Type> _subTypeNotifications = new Dictionary<ActiveMqQueueName, Type>();

        public Dictionary<ActiveMqQueueName, Type> SubTypeNotifications => _subTypeNotifications;

        public  void AddSubTypeNotification(ActiveMqQueueName queueName, Type listenerType)
        {
            if (_subTypeNotifications.ContainsKey(queueName))
                throw new Exception($"Duplicate Notification SubType {queueName}");

            _subTypeNotifications.Add(queueName, listenerType);
        }
    }
}
