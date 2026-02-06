using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.SubModels;

namespace Mediator.Pichak.TransferCheque.Models
{
    public class PichakNaturalSignerOutputTest
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static PichakNaturalSignerOutputTest Set(NaturalSignerInputTest model)
        {
            if (model == null)
                return null;

            return new PichakNaturalSignerOutputTest
            {
                Name = model.Name,
                ShahabId = model.ShahabId,
                IdCode = model.IdCode,
                IdType = model.IdType
            };
        }
    }
}
