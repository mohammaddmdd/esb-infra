using System.Collections.Generic;

namespace Mediator.Ex.In.Ahkam.SearchBlockAndUnblock.Result.Models
{
    public class SearchBlockAndUnblockLetterResponse
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<BlockLetterVO> ResultData { get; set; }
    }
    public class BlockLetterVO
    {
        public string OperationName { get; set; }

        public string LetterIdentifier { get; set; }

        public string ReceiptDate { get; set; }

        public string Title { get; set; }

        public string Number { get; set; }

        public string Date { get; set; }

        public string Deadline { get; set; }

        public string CauseCode { get; set; }

        public string CauseValue { get; set; }

        public string BlockOrUnblockPassword { get; set; }

        public string SwiftCode { get; set; }

        public string Amount { get; set; }

        public string Context { get; set; }

        public string BranchCode { get; set; }
    }
}
