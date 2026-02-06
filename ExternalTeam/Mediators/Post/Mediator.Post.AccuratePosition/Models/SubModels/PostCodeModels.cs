using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Post.AccuratePosition.Models.SubModels
{
    public class InputPostCode
    {
        public int? ClientRowID { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PostCode { get; set; }
    }

    public class OutputPostCode
    {
        public int? ClientRowID { get; set; }
        
        public string PostCode { get; set; }

        public static OutputPostCode Set(InputPostCode inputPostCode)
        { 
            if(inputPostCode is null) return null;

            return new OutputPostCode
            {
                ClientRowID = inputPostCode.ClientRowID,
                PostCode = inputPostCode.PostCode
            };
        }
    }
}
