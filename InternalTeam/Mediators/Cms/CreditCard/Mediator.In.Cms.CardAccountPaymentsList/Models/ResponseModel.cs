using Mediator.In.Cms.CardAccountPaymentsList.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Cms.CardAccountPaymentsList.Models
{
    public class Response
    {

        [JsonProperty("serviceRsCode")]
        public int? ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("cardHolderFullName")]
        public string CardHolderFullName { get; set; }

        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("paymentsList")]
        public List<ResponsePaymentsList> PaymentsList { get; set; }

    }
}