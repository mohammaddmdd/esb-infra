using Mediator.Core.IssueDocument.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Core.IssueDocument.Builders
{
    public abstract class IssueDocumentFactory
    {
        public abstract IBuilder GetIssueType(bool IsSpecialIssueDocument, DispatcherMessage dispatcherMessage,InputRequestModel inputRequestModel);
    }
}