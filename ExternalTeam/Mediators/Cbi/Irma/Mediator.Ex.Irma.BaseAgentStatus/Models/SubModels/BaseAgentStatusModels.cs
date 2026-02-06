using Newtonsoft.Json;

namespace Mediator.Ex.Irma.BaseAgentStatus.Models.SubModels
{
    public class BaseAgentStatusInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AgentUnitNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Mode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Line { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        public bool? PaymentInability { get; set; }

        public int? AgentDateLine { get; set; }

        public int? AgentTimeLine { get; set; }

        public int? AgentDateMode { get; set; }

        public int? AgentTimeMode { get; set; }

        public int? Camera { get; set; }

        public int? AgentDateCamera { get; set; }

        public int? AgentTimeCamera { get; set; }
    }

    public class BaseAgentStatusOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public int AgentUnitNumber { get; set; }

        public int Mode { get; set; }

        public int Line { get; set; }

        public bool IsDeleted { get; set; }

        public bool? PaymentInability { get; set; }

        public int? AgentDateLine { get; set; }

        public int? AgentTimeLine { get; set; }

        public int? AgentDateMode { get; set; }

        public int? AgentTimeMode { get; set; }

        public int? Camera { get; set; }

        public int? AgentDateCamera { get; set; }

        public int? AgentTimeCamera { get; set; }

        public static BaseAgentStatusOutput Set(BaseAgentStatusInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseAgentStatusOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                AgentUnitNumber = inputRequest.AgentUnitNumber,
                Mode = inputRequest.Mode,
                Line = inputRequest.Line,
                IsDeleted = inputRequest.IsDeleted,
                PaymentInability = inputRequest.PaymentInability,
                AgentDateLine = inputRequest.AgentDateLine,
                AgentTimeLine = inputRequest.AgentTimeLine,
                AgentDateMode = inputRequest.AgentDateMode,
                AgentTimeMode = inputRequest.AgentTimeMode,
                Camera = inputRequest.Camera,
                AgentDateCamera = inputRequest.AgentDateCamera,
                AgentTimeCamera = inputRequest.AgentTimeCamera
            };
        }
    }
}
