using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.Models
{
    public class InputRequestModelTest
    {
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;Length(:16)")]
        public string SayadId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:20)")]
        public string SerialNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string RevokeDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChequeMedia { get; set; }

        public string ChallengeCode { get; set; }

        public string TokenType { get; set; }

        public List<string> RequestType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)")]
        public string RevokerShahabId { get; set; }

        public string RevokerIdCode { get; set; }

        public int? RevokerIdentifierType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Owner { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Holder { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CertificateProfileTypeId { get; set; }

        public string CertificateAlias { get; set; }
    }
}
