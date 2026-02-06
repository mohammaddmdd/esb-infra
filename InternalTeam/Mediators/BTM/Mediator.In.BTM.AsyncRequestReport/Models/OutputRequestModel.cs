using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.BTM.AsyncRequestReport.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(string asyncTrackerId)
        {
            return new { trackerId = asyncTrackerId }.ToJson().ConvertToBytes();
        }
    }
}
