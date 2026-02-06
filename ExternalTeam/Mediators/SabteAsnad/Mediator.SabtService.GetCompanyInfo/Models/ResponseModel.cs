using Mediator.SabtService.GetCompanyInfo.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models
{
    public class Response
    {
        [JsonProperty("CBIResponse")]
        public ResponseCBIResponse CBIResponse { get; set; }

        [JsonProperty("SSAAResponse")]
        public ResponseSSAAResponse SSAAResponse { get; set; }
    }
}
