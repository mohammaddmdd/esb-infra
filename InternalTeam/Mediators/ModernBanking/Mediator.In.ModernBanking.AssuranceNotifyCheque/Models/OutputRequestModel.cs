using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.AssuranceNotifyCheque.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel requestModel)
        {
            var RequestBody = new Dictionary<string, object>
                {
                   { "nationalCode",requestModel.NationalCode},
                   { "sayadId",requestModel.SayadId }
                };
            return RequestBody.ToJson().ConvertToBytes();
        }
    }
}
