using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.GetClearedChequeByIdCheque.Models
{
    public class InputRequest
    {
        [Description("اطلاعات مورد نياز براي استعلام")]
        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }

        [Description("كد رهگیری درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }    
}