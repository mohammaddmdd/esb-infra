using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.ModernBanking.SignatureChequeNotify.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel requestModel)
        {
            var RequestBody = new Dictionary<string, object>
                {
                   { "nationalCode",requestModel.NationalCode},
                   { "sayadId",requestModel.SayadNumber},
                };
            return RequestBody.ToJson().ConvertToBytes();
        }
    }
}