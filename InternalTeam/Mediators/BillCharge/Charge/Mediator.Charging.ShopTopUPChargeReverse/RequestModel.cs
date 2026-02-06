using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Charging.ShopTopUPChargeReverse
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
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TraceNo { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ReferenceNo { get; set; }
        public bool AllowUpdateTranactionState { get; set; } = true;
        public TransactionKind TransactionKind { get; set; } = TransactionKind.ShopTopUPChargeReverse;
        public string CreateRequestModel(string senderName, string guid, string productId)
        {
            return new
            {
                Sender = senderName,
                Guid = guid,
                ProductId = int.Parse(productId),
                TraceNo,
                ReferenceNo
            }.ToJson();
        }
    }
}
