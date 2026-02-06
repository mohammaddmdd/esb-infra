using Newtonsoft.Json;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Pol.PolPaymentOrder.Models
{
    public interface IRequestBody { }
    public class InputRequest : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string Identifier { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::3)=>1194")]
        public int IdentifierType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public double Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DestIBAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::5)=>1194")]
        public int TerminalType { get; set; }

        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PurposeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool WithOutInquiry { get; set; }

        public string CreditorFullName { get; set; }

        public string PaymentId { get; set; }

        public string EffectiveDate { get; set; }

        public string PaymentOrderIdentity { get;set; }

        public string ToolId { get; set; }
      
        public string TerminalIp { get; set; }

        public string TerminalId { get; set; }

        internal void Validate()
        {
            if (!string.IsNullOrWhiteSpace(EffectiveDate) && (!Regex.IsMatch(EffectiveDate, @"^(\d{4})/(\d{2})/(\d{2})-(\d{2}):(\d{2}):(\d{2})$") || !PersianDateTimeHelper.TryParse(EffectiveDate + ".000", out _)))
                throw new MediatorException("InvalidInputRequest", 1038, new List<ErrorItem>() { new ErrorItemWithValue { Code = 1207, ParamName = "EffectiveDate", ParamPath = "EffectiveDate", Values = new List<object> { EffectiveDate } } });
        }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("identifier", Identifier);
            dictionary.Add("identifierType", IdentifierType.ToString());
            dictionary.Add("customerNumber", CustomerNumber);
            dictionary.Add("amount", Amount.ToString());
            dictionary.Add("destIBAN", DestIBAN);
            dictionary.Add("terminalType", TerminalType.ToString());
            dictionary.Add("description", Description);
            dictionary.Add("purposeCode", PurposeCode.ToString());
            dictionary.Add("withoutInquiry", WithOutInquiry.ToString());
            dictionary.Add("creditorFullName", CreditorFullName);
            dictionary.Add("paymentId", PaymentId);
            dictionary.Add("effectiveDate", EffectiveDate);
            dictionary.Add("paymentOrderIdentity", PaymentOrderIdentity);
            dictionary.Add("toolId", ToolId);
            dictionary.Add("terminalIp", TerminalIp);
            dictionary.Add("terminalId", TerminalId);
        }
    }
}
