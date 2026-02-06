namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Models.GetBusinessInfoResponses
{
    public class ResponseData
    {

        public string AccountNum { get; set; }
        public string AccountTitle { get; set; }
        public string Iban { get; set; }
        public string CreateBranchCode { get; set; }
        public ResponseAccountType AccountType { get; set; }
        public string CreateDate { get; set; }
        public string LastChangeDate { get; set; }
        public decimal? BesAmount { get; set; }
        public decimal? BedAmount { get; set; }
        public decimal? BlockAmount { get; set; }
        public string BlockDate { get; set; }
        public string StampCount { get; set; }
        public string SignCount { get; set; }
        public string SignDescription { get; set; }
        public List<ResponseCustomerPortions> CustomerPortions { get; set; }
        public decimal? ActualAmount { get; set; }
        public decimal? AvailableAmount { get; set; }
        public ResponseAccountStatus AccountStatus { get; set; }
        public string TrusteeBranchCode { get; set; }
        public List<ResponseCustomer> CustomerList { get; set; }
    }
}
