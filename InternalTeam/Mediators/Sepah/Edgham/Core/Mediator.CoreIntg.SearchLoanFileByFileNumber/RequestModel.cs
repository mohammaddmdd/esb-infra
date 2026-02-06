using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.CoreIntg.SearchLoanFileByFileNumber
{
    public class RequestModel
    {
        [Description("شماره قرارداد/ شماره تسهیلات")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string FileNumber { get; set; }
    }
}
