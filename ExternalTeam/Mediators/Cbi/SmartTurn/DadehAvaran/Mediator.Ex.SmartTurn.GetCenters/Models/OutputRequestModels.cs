using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.GetCenters.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var dictionary = new Dictionary<string, string>();

            if (inputRequest.PageIndex != null)
                dictionary.Add("pageIndex", inputRequest.PageIndex.ToString());

            if (inputRequest.PageSize != null)
                dictionary.Add("pageSize", inputRequest.PageSize.ToString());

            return dictionary;
        }
    }
}
