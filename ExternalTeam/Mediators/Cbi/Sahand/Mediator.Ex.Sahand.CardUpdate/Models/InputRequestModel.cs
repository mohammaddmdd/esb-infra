using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.CardUpdate
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:8)=>1194")]
        public int Trace { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:29)=>1114")]
        public string IranianPAR { get; set; }

        [JsonProperty(Required = Required.Always)]
        public CardInfo CardInfo { get; set; }

        public string ArtWork { get; set; }

        internal void Validate()
        {
            CardInfo.Validate();
        }
    }

    public class CardInfo
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:19)=>1194")]
        public long Pan { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(6:6)=>1417")]
        public int ExpireDate { get; set; }

        public int Cvv2 { get; set; }

        internal void Validate()
        {
            if (!PersianDateTimeHelper.TryParse(ExpireDate.ToString().PadRight(8, '1'), out _))
                throw new MediatorException("RequestExpireDate", 1038, new List<ErrorItemWithValue>() { new ErrorItemWithValue { Code = 1194, ParamName = "ExpireDate", ParamPath = "CardInfo.ExpireDate", Values = new List<object> { ExpireDate } } });
        }
    }
}
