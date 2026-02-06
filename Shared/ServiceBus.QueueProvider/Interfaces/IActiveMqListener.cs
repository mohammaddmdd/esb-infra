using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface IActiveMqListener
    {
        string ConnectionUri { get; set; }
        string QueueUserName { get; set; }
        string QueuePassWord { get; set; }
        int ConcurrentConsumers { get; set; }
        string Destination { get; set; }
        int AcknowledgementMode { get; set; }
        object MessageListener { get; set; }
    }
}
