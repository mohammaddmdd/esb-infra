using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Bi.GetPersonnelDepartmentInfo
{
    public class RequestModel
    {
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1038")]
        public string NationalCode { get; set; }
    }
}
