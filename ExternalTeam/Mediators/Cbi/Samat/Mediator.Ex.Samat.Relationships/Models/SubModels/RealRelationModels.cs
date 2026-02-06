using Newtonsoft.Json;

namespace Mediator.Ex.Samat.Relationships.Models.SubModels
{
    #region response

    public class RealRelationResponse
    {
        [JsonProperty("personNin")]
        public string PersonNin { get; set; }

        [JsonProperty("relationType")]
        public string RelationType { get; set; }
    }

    #endregion

    #region Result

    public class RealRelationResult
    {
        public string PersonNin { get; set; }

        public string RelationType { get; set; }

        public static RealRelationResult Set(RealRelationResponse realRelationResponse)
        {
            if (realRelationResponse is null)
                return null;

            return new RealRelationResult()
            {
                PersonNin = realRelationResponse.PersonNin,
                RelationType = realRelationResponse.RelationType
            };
        }
    }

    #endregion
}
