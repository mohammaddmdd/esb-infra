using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.StartInstance.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int DesignId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DataModel Data { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TransactionTypeCode { get; set; } = "1";
    }

    public class DataModel
    {
        public string DestinationDeposit { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Amount { get; set; }

        public string SourceComment { get; set; }

        public string DestinationComment { get; set; }

        public string PaymentId { get; set; }

        public string DestinationFirstName { get; set; }

        public string DestinationLastName { get; set; }

        public int? CentralBankTransferDetailType { get; set; }
        public List<BatchPayaInfo> BatchPayaInfos { get; set; }
        public string TransactionId { get; set; }
    }
    public class BatchPayaInfo
    {
        public string Comment { get; set; }
        public string PaymentId { get; set; }
        public string BankName { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string IbanNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string TrxAmount { get; set; }
        public int? RowId { get; set; }
    }
}