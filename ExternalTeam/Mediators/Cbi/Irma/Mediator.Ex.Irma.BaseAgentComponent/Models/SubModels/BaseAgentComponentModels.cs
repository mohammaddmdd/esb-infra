using Newtonsoft.Json;

namespace Mediator.Ex.Irma.BaseAgentComponent.Models.SubModels
{
    public class BaseAgentComponentInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AgentUnitNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ComponentId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        public bool? Enable { get; set; }

        public bool? IsUSBCamera { get; set; }
    }

    public class BaseAgentComponentOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public int AgentUnitNumber { get; set; }

        public int ComponentId { get; set; }

        public bool IsDeleted { get; set; }

        public bool? Enable { get; set; }

        public bool? IsUSBCamera { get; set; }

        public static BaseAgentComponentOutput Set(BaseAgentComponentInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseAgentComponentOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                AgentUnitNumber = inputRequest.AgentUnitNumber,
                ComponentId = inputRequest.ComponentId,
                IsDeleted = inputRequest.IsDeleted,
                Enable = inputRequest.Enable,
                IsUSBCamera = inputRequest.IsUSBCamera
            };
        }
    }
}
