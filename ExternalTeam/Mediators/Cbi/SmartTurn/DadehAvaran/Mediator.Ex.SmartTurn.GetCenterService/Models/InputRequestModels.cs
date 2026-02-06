using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SmartTurn.GetCenterService.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد مرکز مورد نظر	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string CenterId { get; set; }

        /// <summary>
        /// شماره صفحه	
        /// </summary>
        public long? PageIndex { get; set; }

        /// <summary>
        /// اندازه صفحه	
        /// </summary>
        public long? PageSize { get; set; }
    }
}
