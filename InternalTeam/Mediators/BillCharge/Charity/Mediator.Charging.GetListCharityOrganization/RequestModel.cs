using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Charging.GetListCharityOrganization
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ClientGuid { get; set; }

        public string TerminalType { get; set; }

        internal byte[] CreateRequestModel(object senderName, object guid, string productId, string terminalType)
        {
            return new
            {
                Guid = guid,
                ProductId = productId,
                Sender = senderName,
                TerminalType = terminalType
            }.ToJson().ConvertToBytes();
        }
    }
}
