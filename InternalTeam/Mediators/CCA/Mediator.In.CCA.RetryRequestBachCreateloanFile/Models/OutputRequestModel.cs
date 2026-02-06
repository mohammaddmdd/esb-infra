using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.CCA.RetryRequestBachCreateloanFile.Models
{
    public static class OutputRequestModel
    {
        public static byte[] CreateRequest(InputRequestModel request)
        {

            return new InputRequestModel
            {
                RequestNumber = request.RequestNumber
            }.ToSafeJson().ConvertToBytes();
        }
    }
}
