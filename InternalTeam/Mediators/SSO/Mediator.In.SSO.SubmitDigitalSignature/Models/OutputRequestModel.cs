using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.SSO.SubmitDigitalSignature.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequest)
        {
            var requestModel = new Dictionary<string, object> {
                   { "guid",$"{inputRequest.ClientId}-{DateTime.Now.ToString("yyyyMMddHHmmss")}06-{inputRequest.RequestId}"},
                   { "client_id", inputRequest.ClientId },
                   { "request_id", inputRequest.RequestId },
                   { "request_type", 6 },
                   { "owner", inputRequest.Owner },
                   { "holder", inputRequest.Holder },
                   { "sign_action", inputRequest.SignAction },
                   { "signature", inputRequest.Signature },
            }.ToJson();
            return requestModel.ConvertToBytes();
        }
    }
}
