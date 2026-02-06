using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.CCA.FailedGrantLoan.Models
{
    internal class OutputRequestModel
    {
        public static void CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel request)
        {

            dispatcherMessage.SecondaryBodyBytes =
                    dispatcherMessage.SecondaryBodyBytes = new InputRequestModel
                    {
                        RequestNumber = request.RequestNumber,
                    }.ToSafeJson().ConvertToBytes();
        }
    }
}
