using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultFacilityInstallmentInterval
    {
        public string FromAmount { get; set; }

        public string ToAmount { get; set; }

        public long? Count { get; set; }

        public static ResultFacilityInstallmentInterval Create(ResponseFacilityInstallmentInterval data)
        {
            if (data is null)
                return null;

            return new ResultFacilityInstallmentInterval()
            {
                FromAmount = data.FromAmount,
                ToAmount = data.ToAmount,
                Count = data.Count
            };
        }
    }
}
