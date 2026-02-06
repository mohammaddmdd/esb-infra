using System.ComponentModel;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Shared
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
