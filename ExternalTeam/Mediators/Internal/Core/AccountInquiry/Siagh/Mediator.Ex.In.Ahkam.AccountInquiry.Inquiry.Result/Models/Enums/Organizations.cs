using System.ComponentModel;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Enums
{
    public enum Organizations
    {
        [Description("بانک مرکزی جمهوری اسلامی ایران")]
        CBI = 1,
        [Description("قوه قضائیه")]
        Judiciary = 2,
        [Description("سامانه فاش بانک مرکزی")]
        CbiFash = 3
    }
}
