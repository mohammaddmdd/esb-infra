using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.BaseAgentServiceStatus.Models.SubModels
{
    public class BaseAgentServiceStatusInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }
        
        [JsonProperty(Required = Required.Always)]        
        public int AgentUnitNumber { get; set; }

        public bool? Alive { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]        
        public string AgentDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;DateTime(yyyy/MM/dd HH:mm:ss)=>1207")]
        public string ServerDateTime { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1114")]
        public string RetrievedIPAddress { get; set; }

        public bool? RequestIPAddress { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:20)=>1114")]
        public string RequestVersion { get; set; }

        public bool? IsSMSSent { get; set; }
    }

    public class BaseAgentServiceStatusOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public int AgentUnitNumber { get; set; }

        public bool? Alive { get; set; }

        public string AgentDateTime { get; set; }

        public string ServerDateTime { get; set; }

        public string RetrievedIPAddress { get; set; }

        public bool? RequestIPAddress { get; set; }

        public string RequestVersion { get; set; }

        public bool? IsSMSSent { get; set; }

        public static BaseAgentServiceStatusOutput Set(BaseAgentServiceStatusInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseAgentServiceStatusOutput
            {
                Operation = inputRequest.Operation,
                AgentUnitNumber = inputRequest.AgentUnitNumber,
                Alive = inputRequest.Alive,
                AgentDateTime = inputRequest.AgentDateTime,
                ServerDateTime = inputRequest.ServerDateTime,
                RetrievedIPAddress = inputRequest.RetrievedIPAddress,
                RequestIPAddress = inputRequest.RequestIPAddress,
                RequestVersion = inputRequest.RequestVersion,
                IsSMSSent = inputRequest.IsSMSSent
            };
        }
    }
}
