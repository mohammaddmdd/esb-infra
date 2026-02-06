using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.GetIssuedStatements.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// کد گروه پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int CardAccountGroupCode { get; set; }

        /// <summary>
        /// تاریخ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IssueDate { get; set; }

        /// <summary>
        /// شماره کارت
        /// </summary>
        public string CardPAN { get; set; }
    }
}