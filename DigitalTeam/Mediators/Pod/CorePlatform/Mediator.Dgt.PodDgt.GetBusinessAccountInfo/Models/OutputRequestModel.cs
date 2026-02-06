using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Set(InputRequest inputRequestModel)
        {
            if (inputRequestModel == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { "businessId" , inputRequestModel.BusinessId }
            };

            return dictionary;
        }
    }
}