using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Irma.BaseNetwork.Models.SubModels
{
    public class BaseNetworkInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:35)=>1114")]
        public string Name { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1114")]
        public string ServerIPAddress { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1114")]
        public string RemoteIPAddress { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:7)=>1114")]
        public string Port { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:25)=>1114")]
        public string Protocol { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        public string OMSID { get; set; }
    }

    public class BaseNetworkOutput
    {
        public int Operation { get; set; }

        public long Id { get; set; }

        public string Name { get; set; }

        public string ServerIPAddress { get; set; }

        public string RemoteIPAddress { get; set; }

        public string Port { get; set; }

        public string Protocol { get; set; }

        public bool IsDeleted { get; set; }

        public string OMSID { get; set; }

        public static BaseNetworkOutput Set(BaseNetworkInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseNetworkOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                Name = inputRequest.Name,
                ServerIPAddress = inputRequest.ServerIPAddress,
                RemoteIPAddress = inputRequest.RemoteIPAddress,
                Port = inputRequest.Port,
                Protocol = inputRequest.Protocol,
                IsDeleted = inputRequest.IsDeleted,
                OMSID = inputRequest.OMSID
            };
        }
    }
}
