using System.ComponentModel;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Enums
{
    public enum PersonTypes
    {
        [Description("حقیقی")]
        RealPerson = 1,
        [Description("حقوقی")]
        LegalPerson = 2,
        [Description("اتباع خارجی")]
        ForeignPerson = 3,
        [Description("حقوقی خارجی")]
        ForeignLegalPerson = 4
    }
}
