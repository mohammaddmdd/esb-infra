using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{

    public record StaticHeaderModel : HeaderModel
    {
        public string Value { get; set; }

        public static StaticHeaderModel Set(StaticHeader staticHeader)
        {
            return new StaticHeaderModel
            {
                OutgoingName = staticHeader.OutgoingName,
                Value = staticHeader.Value,
                ModuleApiId = staticHeader.ModuleApiId,
                ModuleId = staticHeader.ModuleId,
                ModuleApiStepId = staticHeader.ModuleApiStepId
            };
        }
    }
}