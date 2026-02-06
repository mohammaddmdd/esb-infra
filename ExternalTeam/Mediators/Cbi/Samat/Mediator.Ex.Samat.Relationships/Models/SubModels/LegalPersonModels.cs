using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Samat.Relationships.Models.SubModels
{

    #region response

    public class LegalPersonResponse
    {
        [JsonProperty("legalNin")]
        public string LegalNin { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("relations")]
        public List<LegalRelationResponse> LegalRelations { get; set; }
    }

    #endregion

    #region result

    public class LegalPersonResult
    {
        public string LegalNin { get; set; }

        public string FullName { get; set; }

        public List<LegalRelationResult> LegalRelations { get; set; }

        public static LegalPersonResult Set(LegalPersonResponse legalPersonResponse)
        {
            if (legalPersonResponse is null)
                return null;

            return new LegalPersonResult()
            {
                LegalNin = legalPersonResponse.LegalNin,
                FullName = legalPersonResponse.FullName,
                LegalRelations = legalPersonResponse.LegalRelations.AnyNotNull() 
                ? legalPersonResponse.LegalRelations.Select(LegalRelationResult.Set).ToList() 
                : new List<LegalRelationResult> { },
            };
        }
    }

    #endregion
}
