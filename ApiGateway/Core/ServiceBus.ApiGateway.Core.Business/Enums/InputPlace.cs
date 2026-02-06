using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum InputPlace:byte
    {
        Body = 0,
        Header = 1,
        QueryString = 2,
        ClientEntity = 3,
        OAuth = 4,
        Static = 5   //Just For OutputFilter
    }
}
