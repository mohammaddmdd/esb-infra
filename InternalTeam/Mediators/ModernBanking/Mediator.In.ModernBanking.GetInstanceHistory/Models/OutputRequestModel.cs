using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetInstanceHistory.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                { "input.instanceId", inputRequest.InstanceId.ToSafeString()}
            };
        }
    }
}
