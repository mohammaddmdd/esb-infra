using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.DeleteAgents.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            return new Dictionary<string, string>
             {
                   { "agentNationalCode", inputRequestModel.AgentNationalCode }
             }.ToJson().ConvertToBytes(); ;
        }
    }
}
