using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface IExternalNmsFactory
    {
        INmsProducer NmsProducer { get; set; }
        INmsConsumer NmsConsumer { get; set; }
    }
}
