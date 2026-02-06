using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.ModernBanking.GetToken.Models
{
    public class RequestModel
    {
        public static List<KeyValuePair<string, string>> Create(DispatcherMessage dispatcherMessage)
        {

            var res = new 
                List<KeyValuePair<string, string>>();   


            var options = dispatcherMessage.ApiOptions;
            string grantType = options["ModernGrantType"];
            string scope = options["ModernScope"];
            string clientId = options["ModernClientId"];
            string clientSecret = options["ModernClientSecret"];
            
            res.Add(new KeyValuePair<string, string>("grant_type", grantType));    
            res.Add(new KeyValuePair<string, string>("client_id", clientId));    
            res.Add(new KeyValuePair<string, string>("client_secret", clientSecret));    
            res.Add(new KeyValuePair<string, string>("scope", scope));

            return res;
      
        }
    }
}
