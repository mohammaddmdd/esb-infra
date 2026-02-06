using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.QueueProvider.Interfaces;

namespace ServiceBus.QueueProvider.Models
{
    public class ExternalNmsFactory: IExternalNmsFactory
    {
        public INmsProducer NmsProducer { get; set; }
        public INmsConsumer NmsConsumer { get; set; }

        public ExternalNmsFactory() { }

        public ExternalNmsFactory(INmsProducer nmsProducer, INmsConsumer nmsConsumer)
        {
            NmsProducer = nmsProducer;
            NmsConsumer = nmsConsumer;
        }
    }
}
