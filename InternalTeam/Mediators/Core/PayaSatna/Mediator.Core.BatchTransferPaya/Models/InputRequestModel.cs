using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.BatchTransferPaya.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileContent { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileUniqueIdentifier { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
        public string CommissionDepositNumber { get; set; }
        public string DetailType { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string IsRegisterDuplicateFileEnable { get; set; }
        public string AsyncTrackerId { get; set; }
    }
}