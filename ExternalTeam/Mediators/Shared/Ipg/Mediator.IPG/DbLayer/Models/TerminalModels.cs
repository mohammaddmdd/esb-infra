
namespace Mediator.IPG.DbLayer.Models
{
    public class Terminal
    {
        public long TermId { get; set; }

        public long MerchId { get; set; }

        public string PublicKey { get; set; }

        public string Exponent { get; set; }

        public string DepositNumber { get; set; }

        public bool AllowedMultiPayment { get; set; }

        public bool TwoStep { get; set; }
        
        public int? Timeout { get; set; }

        public bool AllowedBillPayment { get; set; }

        public long TerminalType { get; set; }

        public string WebSiteUrl { get; set; }

        public string SmallLogo { get; set; }

        public string LargeLogo { get; set; }

        public int? ChannelType { get; set; }

        public bool AllowedShaparakPayment { get; set; }

        public bool CheckDomain { get; set; }

        public int? MultiPaymentTransferType { get; set; }

        public string ValidAccountList { get; set; }

        public decimal? BankCommission { get; set; }

        public int? AllowedSettlementDays { get; set; }

        public bool AllowedOcp { get; set; }

        public int? ReceiptCountDownTime { get; set; }

        public bool Enabled { get; set; }

        public bool? HasInstantConfirmation { get; set; }

        public bool AllowedToPostMerchantName { get; set; }

        public bool EnableTransactionInCutOff { get; set; }
    }

    public class TerminalSmall
    {
        public long TermId { get; set; }

        public long MerchId { get; set; }       
    }
}
