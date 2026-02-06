using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.Authentication
{
    public class ClaimIdentity
    {
        private string claimValueTypes;
        public IEnumerable<Claim> Claims { get; set; }

        public ClaimIdentity(IEnumerable<Claim> claims)
        {
            Claims = claims;
        }

        public ClaimIdentity(IEnumerable<Claim> claims, string claimValueTypes)
        {
            Claims = claims;
            this.claimValueTypes = claimValueTypes;
        }

    }
}