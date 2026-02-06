using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using Mediator.Dgt.PodDgt.PodBillInquiry.Shared;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.PodBillInquiry
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Set(InputRequest inputRequest ,string body, string ScProductId , string scApiKey)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();

            outputParams.AddRange(new List<KeyValuePair<string, string>>()
                    
            {
                    new KeyValuePair<string, string>("body",body),
                    new KeyValuePair<string, string>(ConstVariables.KeyScProductId,ScProductId),
    
                    new KeyValuePair<string, string>(ConstVariables.KeyScApi,scApiKey)
            });

            return outputParams;
        }
    }
}
