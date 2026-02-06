
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResponseModels
{
    public class ResponseMetaData
    {

        [JsonProperty(PropertyName = "D_PAYMENTBILLNUMBER")]
        public string PaymentBillNumber { get; set; }

        [JsonProperty(PropertyName = "USER_CODE")]
        public string UserCode { get; set; }
    }
}
