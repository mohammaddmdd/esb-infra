using System.ComponentModel;

namespace Test.Unit.Mediators.Customs.SendGuaranteeIssuanceMessage.Builders.RequestModels
{
    public class InputRequest
    {
        [Description("شماره ضمانتنامه گمرک")]      
        public string CustomsGuaranteeNumber { get; set; }

        [Description("تاریخ سررسید ضمانت نامه")]
        public string GuaranteeEndingDate { get; set; }

        [Description("شماره حساب ذینفع")]
        public string BeneficiaryAccountNumber { get; set; }

        [Description("شناسه ملی ضمانت خواه")]
        public string ApplicantNationalId { get; set; }

        [Description("مبلغ ضمانت")]
        public long GuaranteeAmount { get; set; }

        [Description("شماره منحصر به فرد سپام")]
        public string SepamUniqueNumber { get; set; }

        [Description("شماره سریال ضمانت نامه از نظر بانک صادرکننده")]
        public string GuaranteeSerialNumber { get; set; }
    }
}
