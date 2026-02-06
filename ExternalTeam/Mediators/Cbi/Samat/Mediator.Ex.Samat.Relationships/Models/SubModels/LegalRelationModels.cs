using Newtonsoft.Json;

namespace Mediator.Ex.Samat.Relationships.Models.SubModels
{
    #region response

    public class LegalRelationResponse
    {
        [JsonProperty("legalNin")]
        public string LegalNin { get; set; }

        [JsonProperty("relationType")]
        public string RelationType { get; set; }
    }

    #endregion

    #region Result

    public class LegalRelationResult
    {
        public string LegalNin { get; set; }

        public string RelationType { get; set; }

        public static LegalRelationResult Set(LegalRelationResponse legalRelationResponse)
        {
            if (legalRelationResponse is null)
                return null;

            return new LegalRelationResult()
            {
                LegalNin = legalRelationResponse.LegalNin,
                RelationType = legalRelationResponse.RelationType
            };
        }
    }

    #endregion
}
