using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.IssuePayaRequest.Models
{
    public class RequestModel
    {
        public string Comment { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SourceDepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestDepositNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string Amount { get; set; }
        public string DestFirstName { get; set; }
        public string DestLastName { get; set; }
        public string SourceComment { get; set; }
        public string DestComment { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CurrencyIsoCode { get; set; }
        public string PaymentId { get; set; }
        public string Otp { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string CentralBankTransferDetailType { get; set; }
        public string CommissionDepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }
        public byte[] GenerateRequestBodyBytes()
        {
            var requestBody = new Dictionary<string, object>
            {
                {"comment", Comment},
                {"sourceDepositNumber", SourceDepositNumber},
                {"destinationDepositNumber", DestDepositNumber},
                {"amount", Amount.ToSafeDecimal()},
                {"destFirstName", DestFirstName},
                {"destLastName", DestLastName},
                {"srcComment", SourceComment},
                {"destComment", DestComment},
                {"currencyIsoCode", CurrencyIsoCode},
                {"paymentId", PaymentId},
                {"otp", Otp},
                {"centralBankTransferDetailType", CentralBankTransferDetailType.ToSafeInt()},
                {"commissionDepositNumber", CommissionDepositNumber},
                {"transactionId", TransactionId}
            };
            return requestBody.ToJson().ConvertToBytes();
        }
    }
}