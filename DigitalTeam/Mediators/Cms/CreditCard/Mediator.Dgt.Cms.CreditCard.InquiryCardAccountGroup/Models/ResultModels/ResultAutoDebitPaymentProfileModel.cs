using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultAutoDebitPaymentProfile
    {
        public long? Code { get; set; }

        public bool? RetryEnabled { get; set; }

        public decimal? AutoDebitMaxAmount { get; set; }

        public string AutoDebitPaymentOrder { get; set; }

        public long? AutomaticDelayType { get; set; }

        public bool? IsActive { get; set; }

        public long? EnableDisableAutoDebitMaxAmount { get; set; }

        public long? AutomaticDelayDays { get; set; }

        public string Description { get; set; }

        public bool? AutomaticAdjust { get; set; }

        public static ResultAutoDebitPaymentProfile Create(ResponseAutoDebitPaymentProfile data)
        {
            if (data is null)
                return null;

            return new ResultAutoDebitPaymentProfile()
            {
                Code = data.Code,
                RetryEnabled = data.RetryEnabled,
                AutoDebitMaxAmount = data.AutoDebitMaxAmount,
                AutoDebitPaymentOrder = data.AutoDebitPaymentOrder,
                Description = data.Desc,
                AutomaticAdjust = data.AutomaticAdjust,
                AutomaticDelayDays = data.AutomaticDelayDays,
                AutomaticDelayType = data.AutomaticDelayType,
                EnableDisableAutoDebitMaxAmount = data.EnableDisableAutoDebitMaxAmount,
                IsActive = data.IsActive
            };
        }
    }
}
