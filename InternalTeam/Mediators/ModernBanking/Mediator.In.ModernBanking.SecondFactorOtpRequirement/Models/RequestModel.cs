using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.SecondFactorOtpRequirement.Models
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
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string TransactionType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CurrencyIsoCode { get; set; }

        public byte[] GenerateRequestBodyBytes()
        {
            var requestBody = new Dictionary<string, object>
            {
                { "srcDeposit", SourceDepositNumber },
                { "destDeposit", DestDepositNumber },
                { "amount", Amount.ToSafeDecimal() },
                { "trxType", TransactionType.ToSafeInt() },
                { "currencyIsoCode", CurrencyIsoCode.ToSafeInt() }
            };
            return requestBody.ToJson().ConvertToBytes();
        }
    }
}
