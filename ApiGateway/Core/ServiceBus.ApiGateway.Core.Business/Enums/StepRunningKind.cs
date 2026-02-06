using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum StepRunningKind
    {
        [Description("هم‌زمان")]
        Sync = 0,
        [Description("غیر هم‌زمان")]
        Async = 1
    }
}