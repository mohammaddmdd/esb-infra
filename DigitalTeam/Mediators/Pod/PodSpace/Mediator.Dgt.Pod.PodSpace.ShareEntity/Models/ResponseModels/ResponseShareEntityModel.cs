using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels;

public class ResponseShareEntity
{
    [JsonProperty("hash")]
    public string Hash { get; set; }

    [JsonProperty("entity")]
    public ResponseEntity Entity { get; set; }

    [JsonProperty("entityType")]
    public string EntityType { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; }

    [JsonProperty("level")]
    public string Level { get; set; }

    [JsonProperty("expiration")]
    public long? Expiration { get; set; }

    [JsonProperty("creator")]
    public ResponseCreator Creator { get; set; }

    [JsonProperty("person")]
    public ResponsePerson Person { get; set; }

    [JsonProperty("created")]
    public long? Created { get; set; }

    [JsonProperty("updated")]
    public long? Updated { get; set; }

    [JsonProperty("accessList")]
    public List<string> AccessList { get; set; }

}
