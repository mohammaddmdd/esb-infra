using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Models
{
    internal class ResultDataModel
    {
        [JsonProperty("CompanyCode")]
        public string CompanyCode { get; set; }
        [JsonProperty("CompanyName")]
        public string CompanyName { get; set; }
        [JsonProperty("CompanyNameEn")]
        public string CompanyNameEn { get; set; }
        [JsonProperty("Priority")] 
        public string Priority { get; set; }
    }
}
