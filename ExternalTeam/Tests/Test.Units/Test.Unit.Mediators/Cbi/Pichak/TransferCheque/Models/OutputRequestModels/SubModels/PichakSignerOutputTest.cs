using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.SubModels;

namespace Mediator.Pichak.TransferCheque.Models
{
    public class PichakSignerOutputTest
    {
        [JsonProperty("signer")]
        public PichakNaturalSignerOutputTest Signer { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        internal static PichakSignerOutputTest Set(PureSignerInputTest model)
        {
            if (model == null)
                return null;

            return new PichakSignerOutputTest
            {
                Signer = PichakNaturalSignerOutputTest.Set(model.Signer),
                LegalStamp = model.LegalStamp
            };
        }
    }
}
