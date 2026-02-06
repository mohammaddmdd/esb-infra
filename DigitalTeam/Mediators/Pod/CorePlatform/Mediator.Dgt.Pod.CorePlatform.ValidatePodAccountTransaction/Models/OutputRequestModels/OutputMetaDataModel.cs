using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.InputModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.OutputRequestModels
{
    public class OutputMetaData
    {
        [JsonProperty("D_PAYMENTBILLNUMBER")]
        public string PaymentBillNumber { get; set; }

        [JsonProperty("USER_CODE")]
        public string UserCode { get; set; }

        public static OutputMetaData Create(InputRequestMetaData inputMetaData)
        {
            if (inputMetaData is null)
                return null;


            return new OutputMetaData
            {
                PaymentBillNumber = inputMetaData.PaymentBillNumber,
                UserCode = inputMetaData.UserCode
            };

        }
    }
}
