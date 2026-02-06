using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.ModernBanking.SignatureChequeNotifyForAssurance.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel requestModel)
        {
            var RequestBody = new Dictionary<string, object>
                {
                   { "nationalCode",requestModel.NationalCode},
                   { "sayadId",requestModel.SayadNumber},
                   { "chakadCode",requestModel.ChakadCode},
                   { "rsCode",requestModel.RsCode.ToSafeInt()},
                   { "message",requestModel.Message}
                };
            return RequestBody.ToJson().ConvertToBytes();
        }
    }
}