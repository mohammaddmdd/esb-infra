using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{

    public record SystemHeaderModel : HeaderModel
    {
        public SystemHeaderType SystemHeaderType { get; set; }

        public static SystemHeaderModel Set(SystemHeader systemHeader)
        {
            return new SystemHeaderModel
            {
                OutgoingName = systemHeader.OutgoingName,
                SystemHeaderType = systemHeader.SystemHeaderType,
                ModuleApiId = systemHeader.ModuleApiId,
                ModuleId = systemHeader.ModuleId,
                ModuleApiStepId = systemHeader.ModuleApiStepId
            };
        }
    }
}