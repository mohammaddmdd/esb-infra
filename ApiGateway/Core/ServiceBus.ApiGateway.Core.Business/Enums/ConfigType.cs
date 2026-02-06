using System;
using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum ConfigType
    {
        [Description("عملیاتی")]
        Operation = 0,
        [Description("بیزینسی")]
        Business = 1
    }
}
