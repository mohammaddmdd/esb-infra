using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ScopeModuleApiModel : BaseRedisInputModel
    {
        public string ScopeName { get; set; }
        public int ScopeId { get; set; }
        public int ModuleApiId { get; set; }
    }
}
