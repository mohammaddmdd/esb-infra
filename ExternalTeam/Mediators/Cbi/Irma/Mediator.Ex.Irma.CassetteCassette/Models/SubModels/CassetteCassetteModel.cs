using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.CassetteCassette.Models.SubModels
{
    public class CassetteCassetteInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long AgentUnitNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CassetteNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:400)=>1114")]
        public string CassetteInformation { get; set; }

        public long? EventNumber { get; set; }

        public long? StartDate { get; set; }

        public long? StartTime { get; set; }
    }

    public class CassetteCassetteOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public long AgentUnitNumber { get; set; }

        public int CassetteNumber { get; set; }

        public string CassetteInformation { get; set; }

        public long? EventNumber { get; set; }

        public long? StartDate { get; set; }

        public long? StartTime { get; set; }

        public static CassetteCassetteOutput Set(CassetteCassetteInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new CassetteCassetteOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                AgentUnitNumber = inputRequest.AgentUnitNumber,
                CassetteNumber = inputRequest.CassetteNumber ,
                CassetteInformation = inputRequest.CassetteInformation,
                EventNumber = inputRequest.EventNumber,
                StartDate = inputRequest.StartDate,
                StartTime = inputRequest.StartTime
            };
        }
    }
}
