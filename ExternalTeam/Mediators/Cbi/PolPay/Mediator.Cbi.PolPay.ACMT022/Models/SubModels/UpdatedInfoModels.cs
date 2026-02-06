using System.ComponentModel;

namespace Mediator.Cbi.PolPay.ACMT022.Models.SubModels
{
    public class UpdatedInfo
    {
        [Description("نام بروزشده مشتری")]
        public string UpdatedPartyName { get; set; }

        [Description("نشانی بروزشده مشتری")]
        public string UpdatedPartyAddressLine { get; set; }

        [Description("جنسیت بروزشده مشتری")]
        public string UpdatedPartyNamePrefix { get; set; }

        [Description("نام خانوادگی بروزشده مشتری")]
        public string UpdatedPartyFamilyName { get; set; }

        [Description("شماره تلفن همراه بروزشده مشتری")]
        public string UpdatedPartyMobileNumber { get; set; }

        [Description("نشانی پست الکترونیک بروزشده مشتری")]
        public string UpdatedPartyEmailAddress { get; set; }

        [Description("شبا مشتری در بانک ارسال‌کننده متقاضی تغییر")]
        public string UpdatedPartyIBAN { get; set; }

        [Description("نام بروزشده مشتری")]
        public string UpdatedPartyIBANStatus { get; set; }
    }
}
