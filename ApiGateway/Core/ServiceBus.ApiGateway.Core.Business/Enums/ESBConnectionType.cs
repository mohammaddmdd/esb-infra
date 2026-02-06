using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum ESBConnectionType : byte
    {
        [Description("انتقال درخواست بدون تغییر")]
        PassThrough = 1,
        [Description("تولید سرویس REST")]
        GenerateRestApi = 2
    }
}