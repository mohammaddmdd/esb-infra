using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.Provisioning.Models.SubModels
{
    public class TokenInfoResponse
    {
        [JsonProperty("token")]
        public long? Token { get; set; }

        [JsonProperty("expireDate")]
        public long? ExpireDate { get; set; }

        [JsonProperty("tokenSequenceNumber")]
        public long? TokenSequenceNumber { get; set; }

        [JsonProperty("last4")]
        public long? Last4 { get; set; }

        [JsonProperty("iranianPaymentAccountReference")]
        public string IranianPaymentAccountReference { get; set; }

        [JsonProperty("effectiveDate")]
        public long? EffectiveDate { get; set; }

    }

    public class TokenInfoResult
    {
        public long? Token { get; set; }

        public long? ExpireDate { get; set; }

        public long? TokenSequenceNumber { get; set; }

        public long? Last4 { get; set; }

        public string IranianPaymentAccountReference { get; set; }

        public long? EffectiveDate { get; set; }

        public static TokenInfoResult Create(TokenInfoResponse response)
        {
            if (response is null)
                return null;
            return new TokenInfoResult
            {
                Token = response.Token,
                EffectiveDate = response.EffectiveDate,
                ExpireDate = response.ExpireDate,
                TokenSequenceNumber = response.TokenSequenceNumber,
                IranianPaymentAccountReference = response.IranianPaymentAccountReference,
                Last4 = response.Last4
            };
        }
    }
}
