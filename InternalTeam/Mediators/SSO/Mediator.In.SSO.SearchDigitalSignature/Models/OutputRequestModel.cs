using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.SSO.SearchDigitalSignature.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {

            var request = new Dictionary<string, string>()
                    {
                        {"client_id", inputRequest.ClientId },
                        {"request_id", inputRequest.RequestId },
                        {"owner", inputRequest.Owner },
                        {"holder", inputRequest.Holder },
                        {"sign_state" , inputRequest.SignState},
                        {"provider", inputRequest.Provider }
                    };

            if (inputRequest.Take != null)
            {
                request.Add("take", inputRequest.Take.ToSafeString());
            }

            if (inputRequest.Skip != null)
            {
                request.Add("skip", inputRequest.Skip.ToSafeString());
            }

            dispatcherMessage.EndPointModel.QueryStrings = request;
        }
    }
}

