using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.ApiGateway.Core.Infra.Authentication
{
    public class AuthenticationTicket
    {
        public ClaimPrincipal Principal { get; internal set; }
        public AuthenticationProperties Properties { get; set; }
        public string JwtToken { get; set; }
        public string Scheme { get; set; }

        public AuthenticationTicket(ClaimPrincipal principal, string scheme)
        {
            Principal = principal;
            Scheme = scheme;
            Properties = new AuthenticationProperties(new Dictionary<string, string>());
            Principal.Identity = Principal.Identities.FirstOrDefault().Claims.FirstOrDefault(); 
           
           
        }

        public AuthenticationTicket(ClaimPrincipal claimPrincipal, AuthenticationProperties authenticationProperties, string jwtToken)
        {
            Principal = claimPrincipal;
            Properties = authenticationProperties;
            JwtToken = jwtToken;
        }

    }
}