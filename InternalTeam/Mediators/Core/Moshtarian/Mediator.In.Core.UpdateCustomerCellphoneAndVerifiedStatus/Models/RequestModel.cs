using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.UpdateCustomerCellphoneAndVerifiedStatus.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038;Length(11:11);Regex(^(09))")]
        public string CellPhoneNumber { get; set; }
        public string VerifiedCode { get; set; }
        public string ShahkarInquiryId { get; set; }
    }
}
