using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTM.Notifications.Builders
{
    public interface ISubNotificationContainer
    {
        public Dictionary<ActiveMqQueueName, Type> SubTypeNotifications { get; }
    }
}
