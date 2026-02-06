using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { "identityType" , inputRequest.IdentityType }
            };           

            return dictionary;
        }
    }
}
