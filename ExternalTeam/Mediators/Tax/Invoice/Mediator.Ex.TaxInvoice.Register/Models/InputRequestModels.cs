using Mediator.Ex.TaxInvoice.Register.Models.SubModels;
using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;

using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.TaxInvoice.Register.Models
{
    public class InputRequest
    {
        [JsonProperty(PropertyName = "id", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Id { get; set; }

        [JsonProperty(PropertyName = "header")]
        public RequestHeader Header { get; set; }

        [JsonProperty("payments")]
        public List<RequestPayment> Payments { get; set; }

        [JsonProperty(PropertyName = "body")]
        public List<RequestBody> Body { get; set; }

        [JsonProperty("extension")]
        public List<RequestExtension> Extension { get; set; }

        [JsonProperty(PropertyName = "retry")]
        public bool? Retry { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Body == null || !Body.Any())
                errorList.Add(new ErrorItemWithValue { Code = 1313, ParamName = nameof(Body), ParamPath = nameof(Body), Values = null });
            if (Header is null)
                errorList.Add(new ErrorItemWithValue { Code = 3064, ParamName = nameof(Header), ParamPath = nameof(Header), Values = null });
            if (Retry is null)
                errorList.Add(new ErrorItemWithValue { Code = 3064, ParamName = nameof(Retry), ParamPath = nameof(Header), Values = null });

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }
}
