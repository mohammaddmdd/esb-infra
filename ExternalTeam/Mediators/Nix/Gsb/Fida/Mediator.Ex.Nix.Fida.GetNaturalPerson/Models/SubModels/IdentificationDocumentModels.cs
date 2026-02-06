using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetNaturalPerson.Models.SubModels
{
    public class IdentificationDocumentResponse
    {
        [JsonProperty("Number")]
        public string Number { get; set; }

        [JsonProperty("IssueDate")]
        public string IssueDate { get; set; }
        
        [JsonProperty("ExpirationDate")]
        public string ExpirationDate { get; set; }
        
        [JsonProperty("Description")]
        public string Description { get; set; }
        
        [JsonProperty("Type")]
        public TypeResponse Type { get; set; }
    }

    public class IdentificationDocumentResult
    {
        public string Number { get; set; }

        public string IssueDate { get; set; }

        public string ExpirationDate { get; set; }

        public string Description { get; set; }

        public TypeResult Type { get; set; }

        public static IdentificationDocumentResult Create(IdentificationDocumentResponse response)
        {
            if (response is null)
                return null;

            return new IdentificationDocumentResult
            {
                Number = response.Number,
                IssueDate = response.IssueDate,
                ExpirationDate = response.ExpirationDate,
                Description = response.Description,
                Type = TypeResult.Create(response.Type),
            };
        }
    }
}
