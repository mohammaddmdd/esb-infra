using System.ComponentModel;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public enum RunningStrategy
    {
        [Description("ساده")]
        Normal = 0,
        [Description("گروهی ترتیبی")]
        IterateInputSync = 1,
        [Description("گروهی همزمان")]
        IterateInputAsync = 2
    }
}