using System.ComponentModel;

namespace Test.Unit.Mediators.Customs.GuaranteeRenewalInquiry.Builders.RequestModels
{
    public class InputRequest
    {
        [Description("شماره ضمانتنامه گمرک")]
        public string CustomsGuaranteeNumber { get; set; }

        [Description("تاریخ سررسید جدید")]
        public string GuaranteeExpirationDate { get; set; }
    }
}
