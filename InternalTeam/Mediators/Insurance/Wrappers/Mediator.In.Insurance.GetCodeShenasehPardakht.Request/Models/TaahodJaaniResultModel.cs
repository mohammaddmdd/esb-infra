using System.Collections.Generic;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models
{
    public class TaahodJaaniResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<TaahodJaaniResult> ResultData { get; set; }
    }
    public class TaahodJaaniResult
    {
        public decimal CommitmentAmount { get; set; }
        public string Currency { get; set; }

    }
}
