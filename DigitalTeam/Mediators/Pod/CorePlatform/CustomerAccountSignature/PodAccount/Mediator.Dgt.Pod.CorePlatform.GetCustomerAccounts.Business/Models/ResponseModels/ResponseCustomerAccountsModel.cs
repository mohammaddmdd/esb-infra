namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Business.Models.ResponseModels
{
    public class ResponseCustomerAccounts
    {
        public string DepositNumber { get; set; }

        public decimal? Amount { get; set; }

        public string CustomerNumber { get; set; }

        public string AccountTypeCode { get; set; }

        public string AccountTypeName { get; set; }

        public bool? Depositable { get; set; }

        public ResponseCurrency Currency { get; set; }

        public string CurrencySwiftCode { get; set; }

        public bool? Withdrawable { get; set; }

        public string BranchCode { get; set; }

        public string DepositIban { get; set; }

        public string FullName { get; set; }

        public bool? RegisteredInSayyah { get; set; }

        public string RegisteredInSayyahDate { get; set; }

        public string CustomerRelationWithDepositPersian { get; set; }

        public string CustomerRelationWithDepositEnglish { get; set; }

        public string Portion { get; set; }

        public string IndividualOrSharedDeposit { get; set; }

        public bool? LongTerm { get; set; }

        public bool? Special { get; set; }

        public string AccountState { get; set; }

        public string OpeningDate { get; set; }

        public string ExpireDate { get; set; }

        public decimal? TotalAmount { get; set; }

        public decimal? WithdrawableAmount { get; set; }

        public long? UserId { get; set; }


    }
}
