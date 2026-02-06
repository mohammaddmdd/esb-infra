using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.InnerBankCashingForElectronicCheque.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SerialNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FromIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CashingAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string CashingDueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChequeType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChequeMedia { get; set; }

        public List<string> HolderShahabId { get; set; }

        public List<string> HolderIdCode { get; set; }

        public List<int> HolderIdentifierType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string HolderDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int BounceCheque { get; set; }

        public string CarrierShahabId { get; set; }

        public string CarrierIdCode { get; set; }

        public int? CarrierIdentifierType { get; set; }
    }
}
