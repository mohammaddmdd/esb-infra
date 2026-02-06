namespace Mediator.In.Core.GetIbanDetails.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
        public ResModel ResultData { get; set; }

    }

    public class ResModel
    {
        public string DepositNumber { get; set; }
        public string MainCustomerNumber { get; set; }
        public string DepositTitle { get; set; }
        //public string DepositTypeNumber { get; set; }
        public string DepositTypeTitle { get; set; }
        //public string DepositState { get; set; }
        //public List<CurrencyInfoVO> CurrencyInfo { get; set; }
        //public string WithdrawRight { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        //public string DepositIban { get; set; }
        //public string IsSpecial { get; set; }
        //public string IsLongTerm { get; set; }
        //public string OpeningDate { get; set; }
        //public List<string> WithdrawTool { get; set; }
        //public string FollowCode { get; set; }
        //public List<SignerInfoVO> SignerInfo { get; set; }
        //public bool? IsActive { get; set; }
        //public string DepositOldIban { get; set; }
    }
}
