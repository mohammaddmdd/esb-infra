using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Mediator.Ex.SaftehV3Hovita.GuaranteeRequest.Models
{
    public class OutputRequest
    {
        [JsonProperty("guaranteeType")]
        public string GuaranteeType { get; set; }

        [JsonProperty("guaranteeNN")]
        public string GuaranteeNN { get; set; }

        [JsonProperty("guaranteeSanaCheck")]
        public bool GuaranteeSanaCheck { get; set; }

        [JsonProperty("guaranteeCellphone")]
        public string GuaranteeCellphone { get; set; }

        [JsonProperty("guaranteeAccountNumber")]
        public string GuaranteeAccountNumber { get; set; }

        [JsonProperty("guaranteeFullName")]
        public string GuaranteeFullName { get; set; }

        [JsonProperty("guaranteeAddress")]
        public string GuaranteeAddress { get; set; }

        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        [JsonProperty("paymentPlace")]
        public string PaymentPlace { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }



        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                GuaranteeAccountNumber = inputRequest.GuaranteeAccountNumber,
                GuaranteeCellphone = inputRequest.GuaranteeCellphone,
                GuaranteeSanaCheck = inputRequest.GuaranteeSanaCheck,
                GuaranteeFullName = inputRequest.GuaranteeFullName,
                GuaranteeAddress = inputRequest.GuaranteeAddress,
                NationalNumber= inputRequest.NationalNumber,
                GuaranteeType = inputRequest.GuaranteeType,
                PaymentPlace = inputRequest.PaymentPlace,
                PromissoryId = inputRequest.PromissoryId,
                GuaranteeNN = inputRequest.GuaranteeNN,
                Description = inputRequest.Description
            };
        }
    }
}
