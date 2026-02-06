using System.ComponentModel;

namespace Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Enums
{
    public enum PersonType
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

