using Mediator.Dgt.Pod.SSO.ShareKeyId.Shared;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId.Models
{
    public static class OutputRequest
    {
        public static KeyValuePair<string, string> Create(string clientId)
        {
            return new KeyValuePair<string, string>(ConstVariables.SharedClientId, clientId);
        }
    }
}
