using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.CancelInstance.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequest)
        {
            return new Dictionary<string, int>
            {
                { "instanceId",inputRequest.InstanceId },
            }.ToJson().ConvertToBytes();
        }
    }
}




