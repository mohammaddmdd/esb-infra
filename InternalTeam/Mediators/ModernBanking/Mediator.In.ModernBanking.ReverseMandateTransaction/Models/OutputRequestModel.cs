using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Mediator.In.ModernBanking.ReverseMandateTransaction.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequest)
        {
            return new  
            {
                uniqueNumber = inputRequest.UniqueNumber 
            }.ToJson().ConvertToBytes();
        }
    }
}
