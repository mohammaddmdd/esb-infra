using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Charging.GetListCharityOrganization
{
    public class ResponseModel
    {
        
        public string Guid { get; set; }
        public string RsCode { get; set; }
        public string Error { get; set; }
       
        public string Packages { get; set; }
    }
    public class Company
    {
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
        public string CompanyNameEn { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)] 
        public string Priority { get; set; }
    }
}
