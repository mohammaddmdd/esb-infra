using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.Ex.Irma.BaseLocation.Models.SubModels
{
    public class BaseLocationInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:128)=>1114")]
        public string Name { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long ParentCode { get; set; }

        public long? MapID { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        public long? Area { get; set; }

        public long? Population { get; set; }

    }
    public class BaseLocationOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public string Name { get; set; }

        public long ParentCode { get; set; }

        public long? MapID { get; set; }

        public bool IsDeleted { get; set; }

        public long? Area { get; set; }

        public long? Population { get; set; }

        public static BaseLocationOutput Set(BaseLocationInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseLocationOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                Name = inputRequest.Name,
                ParentCode = inputRequest.ParentCode,
                MapID = inputRequest.MapID,
                IsDeleted = inputRequest.IsDeleted,
                Area = inputRequest.Area,
                Population = inputRequest.Population
            };
        }
    }
}
