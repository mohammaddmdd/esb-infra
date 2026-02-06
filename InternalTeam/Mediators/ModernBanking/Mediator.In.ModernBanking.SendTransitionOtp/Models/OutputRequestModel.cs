using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.ModernBanking.SendTransitionOtp.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            return new
            {
                instanceId = inputRequestModel.InstanceId,
                transitionName = inputRequestModel.TransitionName
            }
            .ToJson()
            .ConvertToBytes();
        }
    }
}
