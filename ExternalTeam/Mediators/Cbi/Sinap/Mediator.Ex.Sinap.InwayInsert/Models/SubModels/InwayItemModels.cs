using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sinap.InwayInsert.Models.SubModels
{
    public class InwayItem
    {
        /// <summary>
        ///   مبلغ ریالی			
        /// </summary>
        public long? Amount { get; set; }

        /// <summary>
        ///  تعداد بسته	
        /// </summary>
        public int? Packet { get; set; }

        /// <summary>
        ///   تعداد قطعه		
        /// </summary>
        public int? Piece { get; set; }        

        /// <summary>
        ///  نوع قلم	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string MoneyUnit { get; set; }

        /// <summary>
        ///  وضعیت قلم		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string MoneyStatus { get; set; }
    }
}
