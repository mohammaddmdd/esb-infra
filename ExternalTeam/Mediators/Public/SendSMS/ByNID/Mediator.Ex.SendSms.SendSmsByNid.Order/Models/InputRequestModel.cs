using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.SendSms.SendSmsByNid.Order.Models
{
    public class InputRequest
    {
        [Description("کد ملی")]
        [JsonProperty(Required = Required.Always, ItemConverterType = typeof(ESBJsonConverter), ItemConverterParameters = new object[] { "NumericString=>1194" })]
        public List<string> NationalId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [Description("متن پیام")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Message { get; set; }

        [JsonProperty(Required = Required.Always)]
        [Description("نوع پیام")]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SmsType { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();
            
            if (!NationalId.Any())
                errorList.Add(new ErrorItemWithValue { Code = 3064, ParamName = "NationalId", ParamPath = "NationalId", Values = null });

            if(NationalId.All(n=>string.IsNullOrWhiteSpace(n)))
                 errorList.Add(new ErrorItemWithValue { Code = 3064, ParamName = "NationalId", ParamPath = "NationalId", Values = null });

            if (errorList.Any())
                throw new MediatorException("RequestInvalid", 1038, errorList);
        }


    }
}
