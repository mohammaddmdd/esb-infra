using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.IPG.TransferCardToCard.ShaparakStart
{
    public class Request
    {
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string TrackingNumber { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string SourcePAN { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string DestinationPAN { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int Amount { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string Pin { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string Cvv2 { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string ExpiryDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        public SecurityControlType SecurityControl { get; set; }
        public string ReferenceNumber { get; set; }
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string ApprovalCode { get; set; }
        [JsonConverter(typeof(NonEmptyStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string SourceAddress { get; set; }
        [JsonProperty(Required = Required.Always)]
        public LanguageEnum Localization { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string AcceptorCode { get; set; }
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        [JsonProperty(Required = Required.Always)]
        public string TerminalNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public TerminalType TerminalType { get; set; }
    }

    public enum SecurityControlType
    {
        Unencrypted = 0,
        PinEncrypted = 1,
        Encrypted = 2
    }
    public enum TerminalType
    {
        INTERNET = 1,
        MOBILE = 5,
        MobileSDK = 6,
        ExposedAPI = 7
    }
    public enum LanguageEnum
    {
        Fa = 0,
        En = 1
    }
}
