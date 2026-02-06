using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.BaseSoftware.Models.SubModels
{
    public class BaseSoftwareInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:75)=>1114")]
        public string Name { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:75)=>1114")]
        public string OS { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:10)=>1114")]
        public string Version { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:256)=>1114")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        public string OMSID { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:10)=>1114")]
        public string SoftwareType { get; set; }
    }

    public class BaseSoftwareOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public string Name { get; set; }

        public string OS { get; set; }

        public string Version { get; set; }

        public string Description { get; set; }

        public bool IsDeleted { get; set; }

        public string OMSID { get; set; }

        public string SoftwareType { get; set; }


        public static BaseSoftwareOutput Set(BaseSoftwareInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseSoftwareOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                Name = inputRequest.Name,
                OS= inputRequest.OS,    
                Description = inputRequest.Description,
                IsDeleted = inputRequest.IsDeleted,
                OMSID = inputRequest.OMSID,
                SoftwareType = inputRequest.SoftwareType
            };
        }
    }
}
