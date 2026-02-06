using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultSupportDepositProfile
    { 
        public long? Code { get; set; }

        public string Description { get; set; }

        public long? PurchasePriority { get; set; }

        public long? BalancePriority { get; set; }

        public long? ExtraPaymentPriority { get; set; }

        public bool? TransferSupported { get; set; }

        public bool? TransferToSupported { get; set; }

        public bool? DepositSupported { get; set; }

        public bool? ResolveVarianceSupported { get; set; }

        public bool? RefundPurchaseSupported { get; set; }

        public static ResultSupportDepositProfile Create(ResponseSupportDepositProfile data)
        {
            if (data is null)
                return null;

            return new ResultSupportDepositProfile()
            {
                Code = data.Code,
                Description = data.Desc,
                PurchasePriority = data.PurchasePriority,
                BalancePriority = data.BalancePriority,
                ExtraPaymentPriority = data.ExtraPaymentPriority,
                TransferSupported = data.TransferSupported,
                TransferToSupported = data.TransferToSupported,
                DepositSupported = data.DepositSupported,
                ResolveVarianceSupported = data.ResolveVarianceSupported,
                RefundPurchaseSupported = data.RefundPurchaseSupported
            };
        }
    }
}
