using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;


namespace Mediator.In.Core.TransferPayaAndSatnaRegister.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestinationIban { get; set; }

        public string DestionationDepNum
        {
            get
            {
                return DestinationIban;
            }
        }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverLastName { get; set; }

        public string RecieverFullName
        {
            get
            {
                return RecieverName + " " + RecieverLastName;
            }
        }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsAutoVerify { get; set; }

        public string SrcComment { get; set; }

        public string DetailType {get; set;}

        public string DestComment { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }

        public string SenderNationalCode
        {
            get
            {
                return NationalCode;
            }
        }

        public string TransactionBillNumber { get; set; } = "";

        public string SenderReturnDepositNumber { get; set; } = "";

        public string CustomerNumber { get; set; }

        public string SenderCustomerNumber {
            get
            {
                return CustomerNumber;
            }
        }

        public string CommissionDepositNumber { get; set; }

        public string DestBankCode
        {
            get
            {
                return DestinationIban.ToUpper().Replace("IR", "").Substring(3, 2);
            }
        }

        public string SourceTMBillNumber { get; set; } = "";

        public string ShahabCode { get; set; }

        public string SenderShahabCode
        {
            get
            {
                return ShahabCode;
            }
        }

        public string PostalCode { get; set; }

        public string SenderPostalCode {
            get
            {
                return PostalCode;
            }
        }

        public string SenderName { get; set; }

        public string SenderFamilyName { get; set; }

        public string FullName
        {
            get
            {
                return SenderName + " " + SenderFamilyName;
            }
        }

        public string SenderNameOrCompanyType
        {
            get
            {
                return SenderName;
            }
        }
        public string SenderFamilyNameOrCompanyName
        {
            get
            {
                return SenderFamilyName;
            }
        }

        public string SentToCentralBankIban { get; set; }

        public string TransactionChannelType { get; set; }

        public bool IsFromBox { get; set; }

        public bool? IsGroupCT { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }
    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}