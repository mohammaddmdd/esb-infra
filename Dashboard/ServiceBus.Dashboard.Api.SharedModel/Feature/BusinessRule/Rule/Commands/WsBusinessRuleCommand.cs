using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class WsBusinessRuleCommand
    {
        public string ModuleName { get; set; }
        public string ApiName { get; set; }

    }
}
