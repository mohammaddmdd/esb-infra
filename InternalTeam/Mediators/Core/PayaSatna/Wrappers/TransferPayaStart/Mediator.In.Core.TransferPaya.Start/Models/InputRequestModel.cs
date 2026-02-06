using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.TransferPaya.Start.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestinationIban { get; set; }
        public string SourceDepNum { get; set; }
        public string UserId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverFullName { get; set; }
        public string TransactionBillNumber { get; set; } = "";
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Description { get; set; }
        public bool IsAutoVerify { get; set; }
        public string SenderReturnDepositNumber { get; set; } = "";
        public string TransactionId { get; set; }
        public string GuildCode { get; set; }
        public string Wallet { get; set; }
        public string ProductTypeCode { get; set; }
        public string DetailType { get; set; }
    }
}
