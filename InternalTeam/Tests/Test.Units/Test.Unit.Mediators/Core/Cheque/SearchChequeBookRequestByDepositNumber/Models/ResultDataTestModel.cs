using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequeBookRequestByDepositNumber.Models
{
    public class ResultData
    {
        public string RequestCode { get; set; }
        public string CommittedDepositNumber { get; set; }
        public string RequestDate { get; set; }
        public string RequestBranch { get; set; }
        public string PersonnelCode { get; set; }
        public string ChequeType { get; set; }
        public string ChequeBookCount { get; set; }
        public string Status { get; set; }
    }
}
