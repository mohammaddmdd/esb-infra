using Mediator.Ex.Pod.PodAccountBalance.Models.ResponseModels;


namespace Mediator.Ex.Pod.PodAccountBalance.Models.ResultModels
{
    public class ResultPodAccountBalance
    {
        public long? Id { get; set; }

        public decimal? Amount { get; set; }

        public ResultCurrency Currency { get; set; }

        public string Wallet { get; set; }

        public string WalletName { get; set; }

        public string UniqueId { get; set; }

        public string Number { get; set; }

        public string Sheba { get; set; }

        public bool? Block { get; set; }

        public bool? Active { get; set; }

        public bool? IsAutoSettle { get; set; }

        public bool? HasWillBeBlock { get; set; }

        public bool? HasWithdrawBlock { get; set; }

        public decimal? DebtAmount { get; set; }

        public string Pan { get; set; }

        public bool? CardActive { get; set; }

        public ResultGrantorSupplyAccount GrantorSupplyAccount { get; set; }

        public bool? Cartable { get; set; }

        internal static ResultPodAccountBalance Create(ResponsePodAccountBalance responsePodAccountBalance)
        {
            if (responsePodAccountBalance == null) { return null; }
            return new ResultPodAccountBalance()
            {
                Id = responsePodAccountBalance?.Id,
                Amount = responsePodAccountBalance.Amount,
                Currency = ResultCurrency.Create(responsePodAccountBalance.Currency),
                Wallet = responsePodAccountBalance.Wallet,
                WalletName = responsePodAccountBalance.WalletName,
                UniqueId = responsePodAccountBalance.UniqueId,
                Number = responsePodAccountBalance.Number,
                Sheba = responsePodAccountBalance.Sheba,
                Block = responsePodAccountBalance.Block,
                Active = responsePodAccountBalance.Active,
                IsAutoSettle = responsePodAccountBalance.IsAutoSettle,
                HasWillBeBlock = responsePodAccountBalance.HasWillBeBlock,
                HasWithdrawBlock = responsePodAccountBalance.HasWithdrawBlock,
                DebtAmount = responsePodAccountBalance.DebtAmount,
                Pan = responsePodAccountBalance.Pan,
                CardActive = responsePodAccountBalance.CardActive,
                GrantorSupplyAccount = ResultGrantorSupplyAccount.Create(responsePodAccountBalance.GrantorSupplyAccount),
                Cartable = responsePodAccountBalance.Cartable
            };
        }

    }
}
