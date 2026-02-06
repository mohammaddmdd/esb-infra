using Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Enums;

namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models
{
    public class PodAccountBlockUnblock
    {
        public string TransactionId { get; set; }
        public Port Port { get; set; }
        public string Currency { get; set; }
        public string LetterTitle { get; set; }
        public string LetterDate { get; set; }
        public string BlockLetterCause { get; set; }
        public string LetterCause { get; set; }

        public static PodAccountBlockUnblock Set(string currency, string letterTitle, string letterDate,string letterCause)
        {
            return new PodAccountBlockUnblock
            {
                Port = Port.Siagh,
                Currency = currency,
                LetterTitle = letterTitle,
                LetterDate = letterDate,
                BlockLetterCause = letterCause,
                LetterCause = letterCause,
            };
        }
    }
}
