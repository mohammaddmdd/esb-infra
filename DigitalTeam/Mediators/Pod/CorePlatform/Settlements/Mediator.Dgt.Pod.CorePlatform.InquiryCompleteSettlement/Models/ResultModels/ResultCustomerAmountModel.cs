using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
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

        public static ResultCustomerAmount Create(ResponseCustomerAmount data)
        {
            if (data == null)
                return null;

            return new ResultCustomerAmount()
            {
                Active = data.Active,
                Amount = data.Amount,
                Block = data.Block,
                CardActive = data.CardActive,
                Cartable = data.Cartable,
                DebtAmount = data.DebtAmount,
                DepositNumber = data.DepositNumber,
                HasDepositBlock = data.HasDepositBlock,
                HasWillBeBlock = data.HasWillBeBlock,
                HasWithdrawBlock = data.HasWithdrawBlock,
                Id = data.Id,
                IsAutoSettle = data.IsAutoSettle,
                Number = data.Number,
                Pan = data.Pan,
                Sheba = data.Sheba,
                UniqueId = data.UniqueId,
                Wallet = data.Wallet,
                WalletName = data.WalletName,
                Currency = ResultCustomerAmountCurrency.Create(data.CurrencySrv),
                GrantorSupplyAccount = ResultGrantorSupplyAccount.Create(data.GrantorSupplyAccountSrv),
            };
        }
    }
}