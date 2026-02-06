namespace Mediator.In.Core.OpeningLongTermDeposit.InsertPaya.Models
{
    public class OpenIncapableDepositResultModel
    {

        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
        
        public class ResultDataModel
        {
            public string DepositNumber { get; set; }
            public string Iban { get; set; }
            public string CurrentAmount { get; set; }
            public string CurrentWithdrawableAmount { get; set; }
        }
    }
}