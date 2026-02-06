using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.CreateUser.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel requestModel)
        {
            var RequestBody = new Dictionary<string, object>
                {
                   { "customerNumber",requestModel.CustomerNumber},
                   { "authenticationMethod",requestModel.AuthenticationMethod },
                   { "subsystem",requestModel.Subsystem }

                };
            return RequestBody.ToJson().ConvertToBytes();
        }
    }
}
