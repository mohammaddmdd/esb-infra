using System.Collections.Generic;

namespace Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Models
{
    public class ResultData
    {
        public string TransactionDateTime { get; set; }
        public string CardNumber { get; set; }
        public string TransactionTypeCode { get; set; }
        public string Amount { get; set; }
        public string BankName { get; set; }
        public string TerminalId { get; set; }
        public string TransactionSequenceCounter { get; set; }
        public string ResultCode { get; set; }
        public string SecondCardNumber { get; set; }
        public string CardAccountInfo { get; set; }
        public string NetworkReferenceId { get; set; }
    }
    public class ResultDataModelTest
    {
        public List<ResultData> Result { get; set; }

       
    }
}


