using System;
using System.Collections.Generic;
using System.Text;

namespace BTM.ApplicationService.Temp.Helpers
{
    public static class EndPointAddress
    {
        public static string GetEndPointAddress(this string configUrl, string endPointAddress, bool useDbHost)
        {
            var result = configUrl;
            if (!string.IsNullOrEmpty(endPointAddress) && (useDbHost))
            {
                //result = endPointAddress + (new UriBuilder(configUrl)).Path;
                result = endPointAddress; 
            }
            return result;
        }

    }
}
