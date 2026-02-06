using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.GetShebaInfo.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { "sheba" , inputRequest.Sheba }
            };
            return dictionary;
        }
    }
}
