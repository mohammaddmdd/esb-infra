using System.ComponentModel;

namespace Mediator.Ex.Ahkam.AccountUnBlock.CalcOrder.Enums
{
    public enum Port
    {
        [Description("سرویس پیور")]
        Pure = 0,

        [Description("سرویس بانک مرکزی")]
        Siagh = 1,

        [Description("سرویس پاد")]
        Pod = 2,
    }
}