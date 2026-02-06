using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.SearchNewProof.Models
{
    public class CustomersOnlineDepositsInfoResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<OnlineDepositsInfo> ResultData { get; set; }
    }

    public class OnlineDepositsInfo
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string DepositTypeNumber { get; set; }
    }
}
