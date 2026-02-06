using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Ex.Hoda.GetData.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, MultipartContent> Create(InputRequest inputRequest, string hashData)
        {
            if (inputRequest == null)
                return null;

            var multipartContent = new Dictionary<string, MultipartContent>
                {
                    { "authAssertion",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = inputRequest.AuthAssertion?.ConvertToBytes()
                               }
                    },
                    { "refId",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = inputRequest.RefID?.ConvertToBytes()
                               }
                    },
                    { "hashedData",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = hashData?.ConvertToBytes()
                               }
                    }
                };

            return multipartContent;
        }
    }
}
