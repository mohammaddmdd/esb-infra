using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public enum ImportActionState
    {
        [Description("جدید")]
        Added,
        [Description("غیر فعال شده")]
        Deactivated,
        [Description("تغییر یافته")]
        Changed,
        [Description("بدون تغییر")]
        Unchanged
    }
}
