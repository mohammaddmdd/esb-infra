using Apache.NMS;
using Spring.Messaging.Nms.Core;
using Spring.Messaging.Nms.Listener;
using Spring.Transaction.Support;
using System;

namespace ServiceBus.QueueProvider.Models
{
    internal class SimpleMessageListener : IMessageListener
    {
        private ContainerMessageListener container;
        private ISession session;

        public SimpleMessageListener(ContainerMessageListener container, ISession session)
        {
            this.container = container;
            this.session = session;
        }

        public void OnMessage(IMessage message)
        {
            bool exposeResource = container.ExposeListenerSession;
            if (exposeResource)
            {
                try
                {
                    var holer = new LocallyExposedNmsResourceHolder(session);
                    TransactionSynchronizationManager.BindResource(container.ConnectionFactory, holer);
                }
                catch (Exception ex)
                {
                }
            }
            try
            {
                container.ExecuteListener(session, message);
            }
            finally
            {
                if (exposeResource)
                {
                    TransactionSynchronizationManager.UnbindResource(container.ConnectionFactory);
                }
            }
        }
    }
}
