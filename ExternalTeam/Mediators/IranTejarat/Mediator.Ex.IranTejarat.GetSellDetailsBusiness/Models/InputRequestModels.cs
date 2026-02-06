using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models
{
    public class InputRequest
    {
        [Description("ﺷﻨﺎﺳﻪ ﻣﻠﯽ ﻓﺮوﺷﻨﺪه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SellerNationalCode { get; set; }

        [Description("ﺷﻨﺎﺳﻪ ﻣﻠﯽ ﺧﺮﯾﺪار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BuyerNationalCode { get; set; }

        [Description("ﺗﺎرﯾﺦ ﺳﻨﺪ")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyyMMdd)=>1207")]
        public string DocumentDate { get; set; }

        [Description("ﺷﻤﺎره ﺳﻨﺪ")]
        public long? SellTRDId { get; set; }

        [Description("ﺷﻤﺎره ﻓﺎﮐﺘﻮر")]
        public string DocNumber { get; set; }
    }
}
