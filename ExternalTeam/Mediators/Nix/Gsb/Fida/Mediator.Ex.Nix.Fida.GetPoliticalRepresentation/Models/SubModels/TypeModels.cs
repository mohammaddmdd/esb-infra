using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public class TypeResponse
    {
        [JsonProperty("Id")]
        public long? Id { get; set; }

        [JsonProperty("Type")]
        public string Type { get; set; }
    }

    public class TypeResult
    {
        public long? Id { get; set; }

        public string Type { get; set; }

        public static TypeResult Create(TypeResponse type)
        {
            if (type is null)
                return null;

            return new TypeResult
            {
                Id = type.Id,
                Type = type.Type
            };
        }
    }
}
