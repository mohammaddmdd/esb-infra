using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Charging.CharityPayment
{

    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ClientGuid { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long TraceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long ReferenceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyyMMdd)")]
        public string RequestDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;DateTime(HHmmss)")]
        public string RequestTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1038")]
        public string TerminalType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int RegionIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int BranchIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CompanyCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string PAN { get; set; }
        public string TerminalId { get; set; }

        public string CreateRequestModel(string senderName, string guid, string productId)
        {
            return new
            {
                Sender = senderName,
                Guid = guid,
                ProductId = int.Parse(productId),
                TraceNo,
                ReferenceNo,
                RequestDate,
                RequestTime,
                Amount,
                PAN,
                CompanyCode,
                BranchIndex,
                RegionIndex,
                TerminalType = int.Parse(TerminalType),
                TerminalId
            }.ToJson();
        }
    }
}
