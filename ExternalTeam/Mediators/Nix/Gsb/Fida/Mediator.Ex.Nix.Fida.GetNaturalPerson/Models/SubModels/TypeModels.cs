using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetNaturalPerson.Models.SubModels
{
    public class TypeResponse
    {
        [JsonProperty("Id")]
        public long? Id { get; set; }

        [JsonProperty("Title")]
        public string Title { get; set; }
    }

    public class TypeResult
    {
        public long? Id { get; set; }

        public string Title { get; set; }

        public static TypeResult Create(TypeResponse type)
        {
            if (type is null)
                return null;

            return new TypeResult
            {
                Id = type.Id,
                Title = type.Title,
            };
        }
    }
}
