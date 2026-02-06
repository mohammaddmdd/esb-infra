using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.ResponseModelBuilder
{
    public class ResponseFileNumbers
    {
        [JsonProperty("fileNumber")]
        public string FileNumber { get; set; }
    }
}