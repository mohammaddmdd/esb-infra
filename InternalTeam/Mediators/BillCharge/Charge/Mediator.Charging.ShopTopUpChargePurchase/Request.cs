using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Charging.ShopTopUpChargePurchase
{
    public class Request
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ClientGuid { get; set; }

        public int? OperatorId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string PAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChargeType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string MobileNumber { get; set; }

        public string ChargeMobileNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CompanyCode { get; set; }

        public string Desc { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TopUpType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string TraceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string ReferenceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string BranchIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string RegionIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RequestDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RequestTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string TerminalType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string TerminalCode { get; set; }
        public string TerminalId { get; set; }

        public string CreateRequestModel(string senderName, string guid, string productId)
        {
            return new
            {
                Guid = guid,
                Sender = senderName,
                ProductId = int.Parse(productId),
                OperatorId,
                PAN,
                ChargeType,
                Amount,
                MobileNumber,
                ChargeMobileNumber,
                NationalCode,
                CompanyCode,
                Desc,
                TopupType = TopUpType,
                TraceNo,
                ReferenceNo,
                BranchIndex = int.Parse(BranchIndex),
                RegionIndex = int.Parse(RegionIndex),
                RequestDate,
                RequestTime,
                TerminalType = int.Parse(TerminalType),
                TerminalCode, 
                TerminalId
            }.ToJson();
        }
    }
}
