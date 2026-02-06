using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.CCA.ProcessGetDetails.Models
{
    public class OutputRequestModel
    {
        public static byte[] CreateRequest(InputRequestModel inputRequestModel)
        {

            return new InputRequestModel
            {
                ProcessBusinessId = inputRequestModel.ProcessBusinessId,
            }.ToSafeJson().ConvertToBytes();
        }
    }
}
