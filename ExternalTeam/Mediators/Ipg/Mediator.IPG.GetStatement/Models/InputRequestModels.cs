using Mediator.IPG.GetStatement.Enums;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.IPG.GetStatement.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(5:12)=>2319")]
        public string Pin2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(3:4)=>1114")]
        public string Cvv2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(2:2)=>1111")]
        public string ExpireMonth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(2:2)=>1112")]
        public string ExpireYear { get; set; }

        public string Email { get; set; }

        public string ClientIP { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ModernTerminal Terminal { get; set; }

        public string AppName { get; set; }

        public string CardHolderMobileNo { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!Enum.IsDefined(typeof(ModernTerminal), Terminal))
                errorList.Add(new ErrorItemWithValue() { Code = 2113, ParamName = nameof(Terminal), ParamPath = nameof(Terminal), Values = new List<object> { Terminal } });

            if (CardNumber.Length != 16 && CardNumber.Length != 19)
                errorList.Add(new ErrorItemWithValue() { Code = 1114, ParamName = nameof(CardNumber), ParamPath = nameof(CardNumber), Values = new List<object> { CardNumber } });

            if (errorList.Any())
                throw new MediatorException("InvalidInput", 1038, errorList);
        }
    }
}
