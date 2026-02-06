using Mediator.Ex.Pod.TransferList.Interfaces;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Pod.TransferList.Models
{
    public class Pure : IInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Offset { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::50)=>1194")]
        public int Size { get; set; }

        public string SrcUserId { get; set; }

        public string Wallet { get; set; }

        public string ToolCode { get; set; }

        public string ToolId { get; set; }

        public string Type { get; set; }

        public string FromAmount { get; set; }

        public string ToAmount { get; set; }

        public string TransactionId { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }
    }
}
