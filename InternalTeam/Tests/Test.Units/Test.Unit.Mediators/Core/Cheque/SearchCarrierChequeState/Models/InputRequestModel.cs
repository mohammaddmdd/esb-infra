using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string NationalCode { get; set; }
        public string SayadId { get; set; }
        public int FirstIndex { get; set; }
        public int RequestCount { get; set; } = 7;
        public bool? Ascension { get; set; }
    }
}
