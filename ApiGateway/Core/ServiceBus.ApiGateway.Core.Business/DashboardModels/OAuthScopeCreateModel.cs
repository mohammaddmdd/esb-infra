using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class OAuthScopeCreateModel
    {
        public string Token { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Restricted { get; set; } = false;
        public bool DefaultScope { get; set; } = false;
    }
}
