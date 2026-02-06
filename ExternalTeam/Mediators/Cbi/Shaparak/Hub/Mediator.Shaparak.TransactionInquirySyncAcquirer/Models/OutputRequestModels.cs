using Newtonsoft.Json;
using System;

namespace Mediator.Shaparak.TransactionInquirySyncAcquirer.Models
{
    public class OutputRequest
    {
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        public static OutputRequest Set(InputRequest model)
        {
            if (model == null)
                return null;

            return new OutputRequest
            {
                TrackingNumber = model.TransactionId,
                TransactionId = model.ShaparakTID,
                RegistrationDate = ((long)(model.GregorianTransactionDate - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalMilliseconds).ToString()
            };
        }
    }
}
