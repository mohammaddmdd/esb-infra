using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.TransferPayaAndSatnaRegister.Models
{
    public class ResponseModel
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("RsCode")]
        public int RsCode { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("Amount")]
        public string Amount { get; set; }

        [JsonProperty("RecieverName")]
        public string RecieverName { get; set; }

        [JsonProperty("RecieverLastName")]
        public string RecieverLastName { get; set; }

        [JsonProperty("RecieverFullName")]
        public string RecieverFullName { get; set; }

        [JsonProperty("DestinationDepNum")]
        public string DestinationDepNum { get; set; }

        [JsonProperty("DestinationIban")]
        public string DestinationIban { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("TransactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("EndToEndId")]
        public string EndToEndId { get; set; }

        [JsonProperty("TransactionCode")]
        public string TransactionCode { get; set; }

        [JsonProperty("UserReferenceNumber")]
        public string UserReferenceNumber { get; set; }

        [JsonProperty("ErrorList")]
        public List<ErrorItem> ErrorList { get; set; }

    }
}