using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.External.Pichak.IssueChequeWrapper.Models
{
    public class SamCodeWithBranchResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public string BranchCode { get; set; }
        public string SamCode { get; set; }
    }
}
