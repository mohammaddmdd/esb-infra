using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ard.TransferEscrowDest
{
    interface IRequestBuilder
    {
        Task<string> GenerateEndPointRequest(IRequestManager requestManager, ArdPaymentInvoiceModel invoice, DispatcherMessage dispatcherMessage, ILogger logger);
    }
}
