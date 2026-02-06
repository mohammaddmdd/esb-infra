using System.Collections.Generic;
using Mediator.Shaparak.PayaStatementInquiry.End.Models.SubModels;

namespace Mediator.Shaparak.PayaStatementInquiry.End.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<DepositLogVO> ResultData { get; set; } = new List<DepositLogVO>();
    }
}
