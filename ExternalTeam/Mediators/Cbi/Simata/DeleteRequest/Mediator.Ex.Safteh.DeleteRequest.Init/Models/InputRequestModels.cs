using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Safteh.DeleteRequest.Init.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نوع عملیات حذف درخواست
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OperationType { get; set; }

        /// <summary>
        /// شناسه درخواست متناسب با نوع عملیات
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestId { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SignedPdf { get; set; }

        public string DataToBeDisplayed { get; set; }
    }
}
