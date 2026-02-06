using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Helper;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Ex.Hoda.StartAuth.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, MultipartContent> Create(string spRestId, string spPassword, InputRequest inputRequest, string hashData)
        {
            if (inputRequest == null)
                return null;

            var multipartContent = new Dictionary<string, MultipartContent>
                {
                    { "spRestId",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = spRestId?.ConvertToBytes()
                               }
                    },
                    { "spPassword",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = spPassword?.ConvertToBytes()
                               }
                    },
                    { "spReqId",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = inputRequest.SpReqId?.ConvertToBytes()
                               }
                    },
                    { "serviceId",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = inputRequest.ServiceId.ToString().ConvertToBytes()
                               }
                    },
                    { "hashedData",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = hashData?.ConvertToBytes()
                               }
                    },
                    { "loaID",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = inputRequest.LoaID.ToString().ConvertToBytes()
                               }
                    },
                    { "callBackUrl",  new MultipartContent()
                               {
                                   PropType = MultipartPropType.Text,
                                   Content = inputRequest.CallBackUrl?.ConvertToBytes()
                               }
                    }
                };

            return multipartContent;
        }
    }
}
