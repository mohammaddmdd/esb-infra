using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.QueueProvider.Interfaces;

namespace ServiceBus.QueueProvider.Models
{
    public class ActiveMqListener : IActiveMqListener
    {
        public string ConnectionUri { get; set; }
        public string QueueUserName { get; set; }
        public string QueuePassWord { get; set; }
        public int ConcurrentConsumers { get; set; }
        public string Destination { get; set; }
        public int AcknowledgementMode { get; set; }
        public object MessageListener { get; set; }
    }
}
