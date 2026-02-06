using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.TransferMoney.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SourceDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CurrencyIsoCode { get; set; }

        public string SourceComment { get; set; }

        public string DestinationComment { get; set; }

        public string PaymentId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD HH:MM:SS.fff)")]
        public string TransferDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string MaxRetryIfFailed { get; set; }

        public string Otp { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        public byte[] GenerateRequestBodyBytes()
        {
            var requestBody = new Dictionary<string, object>
            {
                { "sourceDepositNumber", SourceDepositNumber },
                { "destinationDepositNumber", DestDepositNumber },
                { "amount", Amount.ToSafeDecimal() },
                { "currencyIsoCode", CurrencyIsoCode },
                { "sourceComment", SourceComment },
                { "destinationComment", DestinationComment },
                { "paymentId", PaymentId },
                { "maxRetryIfFailed", MaxRetryIfFailed.ToSafeInt() },
                { "otp", Otp },
                { "transactionId", TransactionId }
            };

            if (!string.IsNullOrWhiteSpace(TransferDate))
            {
                var gregorianTransferDate = TransferDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss.fff", "yyyy-MM-ddThh:mm:ss.fffZ");
                requestBody.Add("transferDate", gregorianTransferDate);
            }

            return requestBody.ToJson().ConvertToBytes();
        }
    }
}
