using Apache.NMS;
using Core.Paya.Shared.EsbModels;
using ServiceBus.QueueProvider.Models;
using Core.Paya.ProcessManagerService.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Core.Paya.ProcessManagerService.Models;
using Microsoft.Extensions.Options;
using Core.Paya.Shared.ConfigModels;

namespace Core.Paya.ProcessManagerService.Handler.Services
{
    public class IssueDocumentHandler : IActionStrategy
    {
        private readonly ESBConfig _esbConfig;

        public IssueDocumentHandler(ESBConfig esbConfig)
        {
            _esbConfig = esbConfig;
        }

        public async Task<QueueMessage> CreateQueueRequest(DispatcherMessage dispatcherMessage)
        {
            try
            {
                var model = dispatcherMessage.Body.JsonDeserialize<object>();
                var issueDocModel = IssueDocument.Create(model);
                var queueMessage = GenerateQueueMessage(new IssueDocument());
                return queueMessage;

            }
            catch (Exception)
            {
                throw;
            }
        }

        #region PRIVATE METHODS
        private QueueMessage GenerateQueueMessage(IssueDocument issueDocument)
        {
            if (issueDocument is null)
                return null;

            var reqId = Guid.NewGuid().ToString();
            var message = new QueueMessage()
            {

                CoRelationId = reqId,
                CreateDateTime = DateTime.Now,
                MessageBody = issueDocument.ToSafeJson(),
                MsgPriority = MsgPriority.Highest,
                QueueName = _esbConfig.ESBQueue.WriteQueue,
                TimeOut = TimeSpan.FromSeconds(_esbConfig.ESBQueue.TimeOut),
                TimeToLive = TimeSpan.FromSeconds(_esbConfig.ESBQueue.TimeToLive - 1),
                RequestId = reqId
            };
            return message;
        }

        #endregion
    }
}
