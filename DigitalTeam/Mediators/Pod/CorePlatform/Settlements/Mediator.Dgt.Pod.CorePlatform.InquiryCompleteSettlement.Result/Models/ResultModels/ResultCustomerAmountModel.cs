namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.ResultModels
{
    public class ResultCustomerAmount
    {
        public long? Id { get; set; }

        public decimal? Amount { get; set; }

        public ResultCustomerAmountCurrency Currency { get; set; }

        public string Wallet { get; set; }

        public string WalletName { get; set; }

        public string UniqueId { get; set; }

        public string Number { get; set; }

        public string DepositNumber { get; set; }

        public string Sheba { get; set; }

        public bool? Block { get; set; }

        public bool? Active { get; set; }

        public bool? IsAutoSettle { get; set; }

        public bool? HasWillBeBlock { get; set; }

        public bool? HasWithdrawBlock { get; set; }

        public bool? HasDepositBlock { get; set; }

        public decimal? DebtAmount { get; set; }

        public string Pan { get; set; }

        public bool? CardActive { get; set; }

        public ResultGrantorSupplyAccount GrantorSupplyAccount { get; set; }

        public bool? Cartable { get; set; }
    }
}