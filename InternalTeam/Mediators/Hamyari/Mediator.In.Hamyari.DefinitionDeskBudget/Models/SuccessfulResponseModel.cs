using Newtonsoft.Json;

namespace Mediator.In.Hamyari.DefinitionDeskBudget.Models
{
    public class SuccessfulResponseModel
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("rowVersion")]
        public int RowVersion { get; set; }
    }
}
