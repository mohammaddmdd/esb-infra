using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Cheque.ExternalChequeDeposit.Models
{
    public class InputRequestModelTest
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

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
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
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string AcquireBranchCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<Acquire> Acquires { get; set; }
        public bool? IsChequeSigned { get; set; }
        public bool? IsCreditInstitutionCheque { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool CanBouncedCheque { get; set; }
        public bool? IsSingleCheque { get; set; }
        public string TransactionCauseTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string OwnerTypeCode { get; set; }
        public string OwnerName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string OwnerNationalityCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string OwnerIdentifierCode { get; set; }

        public string OwnerShahabCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string OwnerIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string OwnerBankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string OwnerBranchCode { get; set; }

        public string OwnerBranchCounterCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsGovernmentChequeAcquire { get; set; }

        public string AcquirePaymentCode { get; set; }
        public string AcquireIban { get; set; }
        public string AcquireDigitalIban { get; set; }
        public bool? WithCommission { get; set; }
        public string AcquireTMBNoWithdrawal { get; set; }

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

