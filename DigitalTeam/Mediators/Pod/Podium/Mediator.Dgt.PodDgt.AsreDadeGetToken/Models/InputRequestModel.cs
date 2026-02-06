using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodDgt.AsreDadeGetToken.Models
{
    public class InputRequest
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        /// Valid Types 
        ///Gas,Electricity,Water,TelNow,Tel,Mobile,MobileNow,DrivingOffense
        ///قبض گاز,قبض برق,قبض آب,تلفن ثابت,تلفن ثابت(پایان دوره),تلفن همراه(پایان دوره),تلفن همراه(بروز) - ,خلافی خودرو
        public string Type{ get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Parameter { get; set; }

        public string SecondParameter{ get; set; }

        public string Info { get; set; }

    }
}
