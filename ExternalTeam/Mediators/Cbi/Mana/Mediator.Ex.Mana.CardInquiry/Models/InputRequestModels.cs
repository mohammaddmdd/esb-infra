using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Mana.CardInquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:8)=>1114")]
        public string Trace { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;NonEmptyString=>3064")]
        public string Pan { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Pan.Length != 16 && Pan.Length != 19)
                errorList.Add(new ErrorItemWithValue { Code = 3199, ParamName = nameof(Pan), ParamPath = nameof(Pan), Values = new List<object> { Pan } });

            if (errorList.Any())
                throw new MediatorException("invalid Input", 1038, errorList);
        }
    }
}
