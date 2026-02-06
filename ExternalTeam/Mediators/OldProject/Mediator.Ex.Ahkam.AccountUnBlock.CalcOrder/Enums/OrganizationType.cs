using System.ComponentModel;

namespace Mediator.Ex.Ahkam.AccountUnBlock.CalcOrder.Enums
{
    public enum Organization
    {
        [Description("بانک مرکزی جمهوری اسلامی ایران")]
        CBI = 1,

        [Description("قوه قضائیه")]
        Judiciary = 2,

        [Description("سامانه فاش بانک مرکزی")]
        CbiFash = 3
    }
}
