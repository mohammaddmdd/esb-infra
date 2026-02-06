using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Request.Models
{
    public class TaahodSarneshinResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<TaahodSarneshin> ResultData { get; set; }
    }
    public class TaahodSarneshin
    {
        public decimal CommitmentAmount { get; set; }
        public string Currency { get; set; }
    }
}
