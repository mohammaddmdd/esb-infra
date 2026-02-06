using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string NationalCode { get; set; }

        public List<CompanyPersonInputReq> TheCompanyPersonList { get; set; }
    }

    public class CompanyPersonInputReq
    {
        public string NationalityCode { get; set; }
    }
}
