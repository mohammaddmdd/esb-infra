using Newtonsoft.Json;
using System;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySyncAcquirer.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        public static OutputRequestTest Set(InputRequestTest model)
        {
            if (model == null)
                return null;

            return new OutputRequestTest
            {
                TrackingNumber = model.TransactionId,
                TransactionId = model.ShaparakTID,
                RegistrationDate = ((long)(model.GregorianTransactionDate - new DateTime(1970, 1, 1, 0, 0, 0, 0)).TotalMilliseconds).ToString()
            };
        }
    }
}
