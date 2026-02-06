using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;


namespace Mediator.In.ModernBanking.Transit.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequest)
        {
            return new Dictionary<string, object>
            {
                { "instanceId",inputRequest.InstanceId },
                { "transitionName",inputRequest.TransitionName},
                { "data",new Dictionary<string, bool>
                    {
                        {
                            "IsSigned", inputRequest.Data.IsSigned
                        }
                    }
                },
                { "rowVersion",inputRequest.RowVersion},
                { "otp",inputRequest.OTP},

            }.ToJson().ConvertToBytes();
        }
    }
}