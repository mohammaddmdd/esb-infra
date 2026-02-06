using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.TransferSatnaRequestB2C
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter),"NonEmptyString=>2941")]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Amount { get; set; }
        public string DetailType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Description { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SourceAccount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverNameOrCompanyType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverFamilyNameOrCompanyName { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestinationIban { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestBankCode { get; set; }
        public string InstructionId { get; set; }
        public string RecieverPhoneNumber { get; set; }
        public string RecieverNationalCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "Length(10:10)")]
        public string RecieverPostalCode { get; set; }
        public bool Reversible { get; set; } = true;
        public TransactionChannelType? TransactionChannelType { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public List<Detail> ItemUserMetaData { get; set; }
    }
    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public enum TransactionChannelType
    {
        //شعبه
        TELLER = 01,
        //اینترنت بانک
        INTERNET = 02,
        //همراه بانک
        MOBILE = 03,
        //تلفن بانک
        TELEPHONE = 04,
        //هم بانک
        Hambank = 05,
        //خودپرداز
        ATM = 06,
    }
}
