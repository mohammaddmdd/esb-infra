using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum RulePeriodType : byte
    {
        [Description("روزانه")]
        Daily = 1,
        [Description("هفتگی")]
        Weekly = 7,
        [Description("ماهانه")]
        Monthly = 30
    }
}
