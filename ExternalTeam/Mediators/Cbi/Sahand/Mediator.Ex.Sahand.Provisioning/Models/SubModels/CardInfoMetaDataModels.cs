using Newtonsoft.Json;

namespace Mediator.Ex.Sahand.Provisioning.Models.SubModels
{
    public class CardInfoMetaDataResponse
    {
        [JsonProperty("iranianPaymentAccountReference")]
        public string IranianPaymentAccountReference { get; set; }


        [JsonProperty("last4")]
        public long? Last4 { get; set; }
    }

    public class CardInfoMetaDataResult
    {
        public string IranianPaymentAccountReference { get; set; }

        public long? Last4 { get; set; }

        internal static CardInfoMetaDataResult Create(CardInfoMetaDataResponse response)
        {
            if (response is null)
                return null;

            return new CardInfoMetaDataResult
            {
                IranianPaymentAccountReference = response.IranianPaymentAccountReference,
                Last4 = response.Last4
            };
        }
    }
}
