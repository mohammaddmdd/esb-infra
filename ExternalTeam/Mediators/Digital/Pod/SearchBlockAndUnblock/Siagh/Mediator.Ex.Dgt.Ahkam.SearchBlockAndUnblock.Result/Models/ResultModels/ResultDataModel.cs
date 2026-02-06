using System.Collections.Generic;

namespace Mediator.Ex.Dgt.Ahkam.SearchBlockAndUnblock.Block.Result.Models.ResultModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultBlockInfo> Result { get; set; }
    }
}
