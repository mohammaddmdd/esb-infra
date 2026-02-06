using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Samat.Relationships.Models.SubModels
{
    #region response

    public class RealPersonResponse
    {
        [JsonProperty("personNin")]
        public string PersonNin { get; set; }

        [JsonProperty("fullname")]
        public string FullName { get; set; }

        [JsonProperty("relations")]
        public List<RealRelationResponse> RealRelations { get; set; }
    }

    #endregion

    #region result

    public class RealPersonResult
    {
        public string PersonNin { get; set; }

        public string FullName { get; set; }

        public List<RealRelationResult> RealRelations { get; set; }

        public static RealPersonResult Set(RealPersonResponse realPersonResponse)
        {
            if (realPersonResponse is null)
                return null;

            return new RealPersonResult()
            {
                PersonNin = realPersonResponse.PersonNin,
                FullName = realPersonResponse.FullName,
                RealRelations = realPersonResponse.RealRelations.AnyNotNull() 
                ? realPersonResponse.RealRelations.Select(RealRelationResult.Set).ToList() 
                : new List<RealRelationResult> { },
            };
        }
    }

    #endregion
}
