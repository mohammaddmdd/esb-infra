using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.CCA.ContractSearch.Models
{
    public static class OutputRequestModel
    {
        public static byte[] CreateRequest(InputRequestModel request)
        {
            return new InputRequestModel
            {
                CustomerNumber = request.CustomerNumber,
                ContractType = request.ContractType
            }.ToSafeJson().ConvertToBytes();
        }
    }
}