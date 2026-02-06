using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum ContradictionType
    {
        /// <summary>
        /// وضعیت هایی که هنوز سمت esb مشخص نشده است
        /// </summary>
        UnKownState,
        Success
    }
}
