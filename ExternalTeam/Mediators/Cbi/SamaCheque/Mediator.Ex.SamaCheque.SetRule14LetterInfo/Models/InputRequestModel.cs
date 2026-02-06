using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.SamaCheque.SetRule14LetterInfo.Models
{
    public class InputRequest
    {
        [Description("اطلاعات نامه گواهی")]
        [JsonProperty(Required = Required.Always)]
        public LetterInfo LetterInfo { get; set; }

        [Description("كد رهگيري درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }
}
