using Mediator.Core.IssueDocument.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Core.IssueDocument.Builders
{
    public interface IBuilder
    {
        InputRequestModel InputRequestModel { get; set; }
        DispatcherMessage DispatcherMessage { get; set; }
        public void PrePareInputData();
        public void ValidateRequest();
        public Task AddTransaction(ILogger logger);
        public void GenerateCoreRequest();
        public string CheckExtraInfoRequired();
    }
}