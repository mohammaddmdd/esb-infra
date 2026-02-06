using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Scope
    {
        public Scope()
        {
            ScopeModuleApis = new List<ScopeModuleApi>();
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<ScopeModuleApi> ScopeModuleApis { get; set; }

    }
}
