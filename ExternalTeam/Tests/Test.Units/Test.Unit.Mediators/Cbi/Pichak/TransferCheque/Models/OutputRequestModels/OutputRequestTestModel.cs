using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models;

namespace Mediator.Pichak.TransferCheque.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("holder")]
        public PichakHolderOutputTest Holder { get; set; }

        [JsonProperty("receivers")]
        public List<PichakReceiverOutputTest> Receivers { get; set; }

        [JsonProperty("signers")]
        public List<PichakSignerOutputTest> Signers { get; set; }

        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("acceptTransfer")]
        public int AcceptTransfer { get; set; }

        [JsonProperty("giveBack")]
        public int? GiveBack { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("toIban")]
        public string ToIban { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        internal static OutputRequestTest Create(InputRequestTest model)
        {
            if (model == null)
                return null;

            return new OutputRequestTest
            {
                Holder = PichakHolderOutputTest.Set(model.Holder),
                Receivers = model.Receivers?.Select(PichakReceiverOutputTest.Set).ToList(),
                Signers = model.Signers?.Select(PichakSignerOutputTest.Set).ToList(),
                SayadId = model.SayadId,
                AcceptTransfer = model.AcceptTransfer,
                GiveBack = model.GiveBack,
                Description = model.Description,
                ToIban = model.ToIban,
                Reason = model.Reason
            };
        }
    }
}
