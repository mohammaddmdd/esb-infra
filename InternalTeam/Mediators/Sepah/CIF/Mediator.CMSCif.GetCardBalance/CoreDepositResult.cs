using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.CMSCif.GetCardBalance
{
 
    class CoreDepositResult
    {
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public string IBan { get; set; }

    }
}
