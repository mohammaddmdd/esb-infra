using System.ComponentModel;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public enum AckProcess
    {
        [Description("پیش فرض")]
        None = -1,
        [Description("قبل از پردازش")]
        Before = 0,
        [Description("بعد از پردازش")]
        After = 1
    }
}