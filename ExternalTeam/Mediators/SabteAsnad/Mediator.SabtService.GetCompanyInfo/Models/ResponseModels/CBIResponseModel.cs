using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models.ResponseModels
{
    public class ResponseCBIResponse
    {
        [JsonProperty("respCode")]
        public int? RespCode { get; set; }

        [JsonProperty("accessNo")]
        public string AccessNo { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }
    }
}
