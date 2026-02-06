using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.InputRequestModels
{
    public class Sign
    {
        public string Cms { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int SigningStatus { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string SignerShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TokenType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string SignerOrganizationShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::9)=>1194")]
        public int LegalStamp { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(14:14)=>1114;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string SignDate { get; set; }       
    }
}
