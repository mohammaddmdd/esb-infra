using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum ZoneType : byte
    {
        [Description("ناامن")] Dmz = 0,
        [Description("من")] HttpRequestTrust = 1
    }
}