using System;
using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.ApiGateway.Core.Infra.Authentication
{
    public class ClaimPrincipal
    {

        public ClaimPrincipal()
        {
                Identities = new List<ClaimIdentity>();
        }
        public ClaimPrincipal(ClaimIdentity claimIdentity)
        {
            if (Identities == null)
                Identities = new List<ClaimIdentity>();
            Identities.Add(claimIdentity);
        }

        public ClaimPrincipal(List<ClaimIdentity> claimIdentities)
        {
            if (!claimIdentities.Any())
                throw new System.Exception("Empty claimIdentities List.");
            if (Identities == null)
                Identities = new List<ClaimIdentity>();
            Identities.AddRange(claimIdentities);
        }

        public List<ClaimIdentity> Identities { get; set; }

        public Claim Identity
        {
            get;
            set;
        }

        public Claim FindFirst(string claimKey)
        {
           return Identities?.FirstOrDefault()?.Claims?.FirstOrDefault(w=>w.Name == claimKey);
        }

        public void AddIdentities(IEnumerable<ClaimIdentity> identities)
        {
            if (Identities ==null)
                Identities = new List<ClaimIdentity>();
            Identities.AddRange(identities);
        }

        public void AddIdentity(ClaimIdentity claimIdentity)
        {
            if (Identities == null)
                Identities = new List<ClaimIdentity>();
            Identities.Add(claimIdentity);
        }
    }
}
