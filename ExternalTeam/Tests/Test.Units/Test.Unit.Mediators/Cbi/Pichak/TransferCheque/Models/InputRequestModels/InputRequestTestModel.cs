using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models
{
    public class InputRequestTest
    {
        public PureHolderInputTest Holder { get; set; }

        public List<PureReceiverInputTest> Receivers { get; set; }

        public List<PureSignerInputTest> Signers { get; set; }

        public string SayadId { get; set; }

        public int AcceptTransfer { get; set; }

        public int? GiveBack { get; set; }

        public string Description { get; set; }

        public string ToIban { get; set; }

        public string Reason { get; set; }        
    }                
}
