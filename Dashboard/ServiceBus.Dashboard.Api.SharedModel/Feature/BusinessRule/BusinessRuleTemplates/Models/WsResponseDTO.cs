
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Models
{
    public class WsResponseDTO
    {
        public int RsCode { get; set; } = 0;
        public bool IsSuccess { get; set; } = false;
        public string Message { get; set; }
        public object ResultData { get; set; }

        public void Set(object businessRuleTemplatesResult)
        {
            RsCode = 1;
            IsSuccess = true;
            ResultData = businessRuleTemplatesResult;
        }
    }
}