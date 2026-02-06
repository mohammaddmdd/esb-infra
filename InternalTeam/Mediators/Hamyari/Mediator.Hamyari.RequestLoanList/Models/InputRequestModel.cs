using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Globalization;

namespace Mediator.Hamyari.RequestLoanList.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string CustomerNumber { get; set; }
        public string SerialNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string FromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ToDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int PageNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int PageSize { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string CustomerNum { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string PanelType { get; set; }
    }
    public enum PanelType
    {
        InternetBankPanel,
        EsbCustomerMobileBank,
        EsbCustomerPishkhan
    }
}
