using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.BCP.InquiryTypeList.Models
{
    internal class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> Iban { get; set; }
    }
}
