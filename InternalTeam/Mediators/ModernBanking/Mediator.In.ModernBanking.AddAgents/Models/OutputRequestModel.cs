using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.AddAgents.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            return new Dictionary<string, object>
            {
                { "agentNationalCodes", inputRequestModel.AgentNationalCodes.Select(item => item).ToList() }
            }
            .ToJson()
            .ConvertToBytes();
        }
    }
}
