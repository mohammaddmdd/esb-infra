using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum BusinessRuleTemplateInputType : byte
    {
        [Description("تکی")]
        Single = 0,

        [Description("دوتایی")]
        Double = 1,

        [Description("لیست")]
        List = 2
    }
}