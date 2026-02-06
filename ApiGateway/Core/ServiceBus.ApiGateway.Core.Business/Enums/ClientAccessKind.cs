using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum ClientAccessKind
    {
        [Description("لیست سیاه")]
        BlackList = 0,
        [Description("لیست سفید")]
        WhiteList = 1,
    }
}