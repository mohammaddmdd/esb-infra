using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Authentication.OAuth2
{

    public class Header
    {
        public string Kid { get; set; }
        public string Alg { get; set; }
    }
}
