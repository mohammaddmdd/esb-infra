using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners
{
    public abstract class JobMessageHandler<TJobMessage> : IScopeLifeCycleMessageHandler<TJobMessage> where TJobMessage : IMessageToHandle
    {
        private readonly ILogger<JobMessageHandler<TJobMessage>> _logger;
        protected int retryCount = 0;

        protected JobMessageHandler(ILogger<JobMessageHandler<TJobMessage>> logger)
        {
            _logger = logger;
        }

        public Task HandleAsync(TJobMessage jobMessage, int retriedBefore = 0, string exQname = "")
        {
            retryCount = retriedBefore + 1;

            //if (string.IsNullOrWhiteSpace(jobMessage?.RequestId)
            //{
                //_logger.LogError("JobMessage with no requestId/transactionId");
                //SetAsPoisionedPill(jobMessage).Wait();
            //}
            //else
                Handle(jobMessage).Wait();
            
            return Task.CompletedTask;
        }

        //protected abstract Task SetAsPoisionedPill(TJobMessage jobMessage);

        protected abstract Task Handle(TJobMessage jobMessage);
    }
}
