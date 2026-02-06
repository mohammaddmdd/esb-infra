using Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models.ResultModels;

namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models
{
    public class SearchBlockAndUnblockLetterResponse
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }
    
}
