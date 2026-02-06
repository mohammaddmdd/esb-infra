using Newtonsoft.Json;
using Mediator.Ex.Sahand.CardUpdate.Models.SubModels;

namespace Mediator.Ex.Sahand.CardUpdate
{
    public class OutputRequestModel
    {
        [JsonProperty("trace")]
        public int Trace { get; set; }

        [JsonProperty("iranianPaymentAccountReference")]
        public string IranianPaymentAccountReference { get; set; }

        [JsonProperty("encCardInfo")]
        public DigitalEnvelope EncCardInfo { get; set; }

        [JsonProperty("artWork")]
        public string ArtWork { get; set; }

        internal static OutputRequestModel Set(InputRequestModel requestModel, DigitalEnvelope encCardInfo)
        {
            if (requestModel == null)
                return null;

            return new OutputRequestModel()
            {
                Trace = requestModel.Trace,
                IranianPaymentAccountReference = requestModel.IranianPAR,
                ArtWork = requestModel.ArtWork,
                EncCardInfo = encCardInfo
            };
        }
    }
}
