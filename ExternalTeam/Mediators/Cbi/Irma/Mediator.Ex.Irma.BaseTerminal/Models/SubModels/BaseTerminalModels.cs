using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.BaseTerminal.Models.SubModels
{
    public class BaseTerminalInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:35)=>1114")]
        public string Name { get; set; }

        public long? ParentCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:256)=>1114")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        public int? ServiceStatus { get; set; }

        public string OMSID { get; set; }
    }

    public class BaseTerminalOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public string Name { get; set; }

        public long? ParentCode { get; set; }

        public string Description { get; set; }

        public bool IsDeleted { get; set; }

        public int? ServiceStatus { get; set; }

        public string OMSID { get; set; }

        public static BaseTerminalOutput Set(BaseTerminalInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseTerminalOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                Name = inputRequest.Name,
                ParentCode = inputRequest.ParentCode,
                Description = inputRequest.Description,
                IsDeleted = inputRequest.IsDeleted,
                ServiceStatus = inputRequest.ServiceStatus,
                OMSID = inputRequest.OMSID
            };
        }
    }
}
