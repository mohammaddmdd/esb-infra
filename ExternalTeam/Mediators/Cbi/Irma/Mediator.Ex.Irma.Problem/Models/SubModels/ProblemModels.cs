using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.Problem.Models.SubModels
{
    public class ProblemInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ComponentId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AgentUnitNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int EventNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int StartDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int StartTime { get; set; }
        
        public int? EndDate { get; set; }
        
        public int? EndTime { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string ServerDateTime { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string ServerUpdateDateTime { get; set; }
    }

    public class ProblemOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public int ComponentId { get; set; }

        public int AgentUnitNumber { get; set; }

        public int EventNumber { get; set; }

        public int StartDate { get; set; }

        public int StartTime { get; set; }

        public int? EndDate { get; set; }

        public int? EndTime { get; set; }

        public string ServerDateTime { get; set; }

        public string ServerUpdateDateTime { get; set; }

        public static ProblemOutput Set(ProblemInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new ProblemOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                ComponentId = inputRequest.ComponentId,
                AgentUnitNumber = inputRequest.AgentUnitNumber,
                EventNumber = inputRequest.EventNumber,
                StartDate = inputRequest.StartDate,
                StartTime = inputRequest.StartTime,
                EndDate = inputRequest.EndDate,
                EndTime = inputRequest.EndTime,
                ServerDateTime = inputRequest.ServerDateTime,
                ServerUpdateDateTime = inputRequest.ServerUpdateDateTime
            };
        }
    }
}
