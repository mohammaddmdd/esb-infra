using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.SubModels;

namespace Mediator.Pichak.TransferCheque.Models
{
    public class PichakHolderOutputTest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }       


        internal static PichakHolderOutputTest Set(PureHolderInputTest model)
        {
            if (model == null)
                return null;

            return new PichakHolderOutputTest
            {
                ShahabId = model.ShahabId,
                IdCode = model.IdCode,
                IdType = model.IdType,
            };
        }
    }
}
