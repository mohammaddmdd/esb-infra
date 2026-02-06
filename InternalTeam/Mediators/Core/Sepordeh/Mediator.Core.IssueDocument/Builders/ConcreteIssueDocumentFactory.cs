using Mediator.Core.IssueDocument.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;


namespace Mediator.Core.IssueDocument.Builders
{
    public class ConcreteIssueDocumentFactory : IssueDocumentFactory
    {
        public override IBuilder GetIssueType(bool IsSpecialIssueDocument, DispatcherMessage dispatcherMessage,InputRequestModel inputRequestModel)
        {
            switch (IsSpecialIssueDocument)
            {
                case false:
                    return new NonSpecialIssueDocumentBuilder(inputRequestModel, dispatcherMessage);
                default:
                    return new SpecialIssueDocumentBuilder(inputRequestModel, dispatcherMessage);
            }
        }
    }
}