using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ChequeNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string ChequeDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ChequeType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ChequeMedia { get; set; }
        public string AcquireIban { get; set; }

        public string AcquireDepositNumber { get; set; }

        public string AcquireTransferMoney { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CarrierNationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CarrierNationality { get; set; }

        public string CarrierLastName { get; set; }
        public string CarrierName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RearImage { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FrontImage { get; set; }
        public List<Acquire> Acquires { get; set; }
        public string AcquireBranchCode { get; set; }
        public bool CanBouncedCheque { get; set; }
        public bool IsChequeSigned { get; set; }
    }

    public class Acquire
    {
        [JsonProperty(Required = Required.Always)]
        public bool RealCustomer { get; set; }

        public string Name { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string NationalityCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string NationalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)")]
        public string ShahabCode { get; set; }

    }
    public class AcquireCoreObject
    {
        [JsonProperty("real")]
        public bool RealCustomer { get; set; }

        [JsonProperty("title")]
        public string Name { get; set; }

        [JsonProperty("nationalityCode")]
        public string NationalityCode { get; set; }

        [JsonProperty("identifier")]
        public string NationalCode { get; set; }

        [JsonProperty("shahabServiceCode")]
        public string ShahabCode { get; set; }

    }
}

