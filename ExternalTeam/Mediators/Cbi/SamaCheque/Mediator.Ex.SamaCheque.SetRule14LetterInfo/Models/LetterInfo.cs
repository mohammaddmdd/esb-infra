using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.SetRule14LetterInfo.Models
{
    public class LetterInfo
    {
        [Description("تاریخ نامه گواهی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterDate { get; set; }

        [Description("شماره نامه گواهی ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterNumber { get; set; }

        [Description("كد رهگيري چك")]
        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }
    }
}
