using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeBlock.Models
{
    public class BlockChequeTest
    {
        public string SayadId { get; set; }

        public BlockerTest Blocker { get; set; }

        public BlockerTest BlockerAgent { get; set; }

        public string RequestDate { get; set; }

        public string ReasonCode { get; set; }

        public string LetterNumber { get; set; }

        public string LetterDate { get; set; }
    }
}
