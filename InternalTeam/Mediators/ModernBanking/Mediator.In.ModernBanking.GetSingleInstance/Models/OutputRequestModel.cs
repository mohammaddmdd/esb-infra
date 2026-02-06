using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.GetSingleInstance.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                { "input.instanceId", inputRequest.InstanceId.ToString()}
            };
        }
    }
}