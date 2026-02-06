using System.Collections.Generic;

namespace Mediator.Cms.GetCardDepositNumber
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string MainDepositNumber { get; set; }
        public List<AccountNumber> ResultData { get; set; }
    }
    public class AccountNumber
    {
        public string SubAccountNumber { get; set; }
    }
}
