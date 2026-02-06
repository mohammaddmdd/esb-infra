using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public enum RuleTemplateTypeDTO
    {
        [Description("داخلی")]
        Internal = 0,

        [Description("سرویس محور")]
        ServiceOriented = 1,

        [Description("خروجی")]
        OuTPut = 2,

        [Description("فیلتر خروجی")]
        OutPutFilter = 3
    }
}
