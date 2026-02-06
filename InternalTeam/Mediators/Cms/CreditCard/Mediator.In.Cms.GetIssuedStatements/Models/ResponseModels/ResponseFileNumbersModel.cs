using Newtonsoft.Json;

namespace Mediator.In.Cms.GetIssuedStatements.Models.ResponseModels
{
    internal class ResponseFileNumbers
    {
        [JsonProperty("fileNumber")]
        public string FileNumber { get; set; }
    }
}