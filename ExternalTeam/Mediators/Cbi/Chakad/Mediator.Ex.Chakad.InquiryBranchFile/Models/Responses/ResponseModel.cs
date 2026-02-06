using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses
{
    public class Response
    {
        [JsonExtensionData]
        public Dictionary<string, object> ExtentionData { get; set; }
    }
}
