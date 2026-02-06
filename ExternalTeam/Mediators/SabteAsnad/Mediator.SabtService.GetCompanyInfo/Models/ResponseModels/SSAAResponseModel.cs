using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models.ResponseModels
{
    public class ResponseSSAAResponse
    {
        [JsonProperty("accessNo")]
        public string AccessNo { get; set; }

        [JsonProperty("finalAcceptanceDate")]
        public string FinalAcceptanceDate { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("theReceiveUnit")]
        public ResponseTheReceiveUnit TheReceiveUnit { get; set; }

        [JsonProperty("theCICompanyType")]
        public ResponseTheCICompanyType TheCICompanyType { get; set; }
    }
}
