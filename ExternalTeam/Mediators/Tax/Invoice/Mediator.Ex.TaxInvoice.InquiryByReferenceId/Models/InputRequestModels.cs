using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.TaxInvoice.InquiryByReferenceId.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(ESBJsonConverter), ItemConverterParameters = new object[] { "NonEmptyString=>3064;" })]
        public List<string> ReferenceIds { get; set; }
    }
}
