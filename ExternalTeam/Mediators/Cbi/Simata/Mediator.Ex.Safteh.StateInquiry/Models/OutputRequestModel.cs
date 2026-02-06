using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.StateInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("issuerNN")]
        public string IssuerNN { get; set; }

        [JsonProperty("issuerSanaCode")]
        public string IssuerSanaCode { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        public static OutputRequest Create(InputRequest request)
        {
            if (request == null)
                return null;

            return new OutputRequest()
            {
                IssuerNN = request.IssuerNN,
                IssuerSanaCode = request.IssuerSanaCode,
                PromissoryId = request.PromissoryId
            };
        }
    }
}
