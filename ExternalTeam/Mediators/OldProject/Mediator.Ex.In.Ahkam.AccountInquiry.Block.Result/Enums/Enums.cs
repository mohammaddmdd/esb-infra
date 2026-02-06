using System.ComponentModel;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Block.Result.Enums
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

    public enum Port
    {
        Pure,
        Siagh,
        Pod
    }
}
