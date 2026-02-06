using System.ComponentModel;

namespace Test.Unit.Mediators.Customs.PreGuaranteeIssuanceInquiry.Builders.RequestModels
{
    public class InputRequest
    {
        [Description("شماره ضمانتنامه گمرک")]
        public string CustomsGuaranteeNumber { get; set; }

        [Description("تاریخ سررسید جدید")]
        public string GuaranteeExpirationDate { get; set; }

        [Description("شماره حساب ذینفع")]
        public string BeneficiaryAccountNumber { get; set; }

        [Description("شناسه ملی ضمانت خواه")]
        public string ApplicantNationalId { get; set; }

        [Description("مبلغ ضمانت")]
        public long GuaranteeAmount { get; set; }
    }
}
