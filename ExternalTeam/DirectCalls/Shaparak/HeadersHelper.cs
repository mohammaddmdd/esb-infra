using System;
using System.Collections.Generic;
using System.Text;

namespace Shaparak
{
    public static class HeadersHelper
    {
        public static void AddHeader(Dictionary<string, string> keyValues, string headerKey, string headerValue)
        {
            if (!keyValues.ContainsKey(headerKey))
                keyValues.Add(headerKey, headerValue);
            else
                keyValues[headerKey] = headerValue;
        }
    }
}
