using Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Result.Models.SubModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.FinalizePromissoryWithPayment.Result.Models
{
    public class ResultData
    {
        public string PromissoryId { get; set; }

        public string MultiSignedPdf { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UserReferenceNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long? PaymentId { get; set; }


        internal static ResultData Set(SaftehResult saftehResult, SatnaResult satnaResult = null)
        {
            if (saftehResult == null && satnaResult == null)
                return null;

            return new ResultData()
            {
                PromissoryId = saftehResult?.ResultData?.PromissoryId,
                MultiSignedPdf = saftehResult?.ResultData?.MultiSignedPdf,
                UserReferenceNumber = satnaResult?.UserReferenceNumber,
                TransactionDate = satnaResult?.TransactionDate,
                TransactionId = satnaResult?.TransactionId,
                TransactionCode = satnaResult?.TransactionCode,
                PaymentId = saftehResult?.ResultData?.PaymentId
            };
        }
    }
}
