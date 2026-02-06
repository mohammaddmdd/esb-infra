using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.BusinessRuleServiceBasic
{
    public class RequestModel
    {
        public RuleEngineServiceMediatorModel UserId { get; set; }  
        public RuleEngineServiceMediatorModel Name { get; set; }  
        public RuleEngineServiceMediatorModel Mobile { get; set; }  
        public RuleEngineServiceMediatorModel UserName { get; set; }  
        public RuleEngineServiceMediatorModel Password { get; set; }  
    }
}
