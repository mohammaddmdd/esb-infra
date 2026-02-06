using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models.SubModels
{
    public class TokenInfoResponse
    {
        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }
    }

    public class TokenInfoResult
    {
        public string TokenRequestorId { get; set; }

        public string TokenUniqueReference { get; set; }

        public int? Status { get; set; }

        internal static TokenInfoResult Set(TokenInfoResponse tokenInfo)
        {
            if (tokenInfo == null)
                return null;

            return new TokenInfoResult
            {
                TokenRequestorId = tokenInfo.TokenRequestorId,
                TokenUniqueReference = tokenInfo.TokenUniqueReference,
                Status = tokenInfo.Status
            };
        }
    }
}
