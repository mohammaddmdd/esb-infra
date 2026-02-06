using Newtonsoft.Json;

namespace Mediator.Ex.Irma.BaseAgentCustomer.Models.SubModels
{
    public class BaseAgentCustomerInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AgentUnitNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CustomerId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }       
    }

    public class BaseAgentCustomerOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public int AgentUnitNumber { get; set; }

        public int CustomerId { get; set; }

        public bool IsDeleted { get; set; }       

        public static BaseAgentCustomerOutput Set(BaseAgentCustomerInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseAgentCustomerOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,                
                AgentUnitNumber = inputRequest.AgentUnitNumber,
                CustomerId = inputRequest.CustomerId,
                IsDeleted = inputRequest.IsDeleted               
            };
        }
    }
}
