using System.ComponentModel;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command
{
    public enum ReverseGroupConfig
    {
        [Description("درخواست ناموفق")]
        UnSuccess = 0,
        [Description("خطای سرویس دهنده")]
        ServiceUnavilible = 1
    }
}