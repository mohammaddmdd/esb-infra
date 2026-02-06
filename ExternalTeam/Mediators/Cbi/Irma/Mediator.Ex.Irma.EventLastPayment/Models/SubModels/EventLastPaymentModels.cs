using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.EventLastPayment.Models.SubModels
{
    public class EventLastPaymentInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int UnitNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string ServerDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsSMSSent { get; set; }
    }

    public class EventLastPaymentOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public int UnitNumber { get; set; }

        public string ServerDateTime { get; set; }

        public bool IsSMSSent { get; set; }

        public static EventLastPaymentOutput Set(EventLastPaymentInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new EventLastPaymentOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                UnitNumber = inputRequest.UnitNumber,
                ServerDateTime = inputRequest.ServerDateTime,
                IsSMSSent = inputRequest.IsSMSSent
            };
        }
    }
}