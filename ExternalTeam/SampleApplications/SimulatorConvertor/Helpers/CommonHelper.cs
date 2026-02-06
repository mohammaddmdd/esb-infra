using System.Collections.Generic;
using System.Linq;

namespace SimulatorConvertor.Helpers
{
    public static class CommonHelper
    {
        public static string ConvertDictionaryToJson(Dictionary<string, object> responseHeaders)
        {
            var responseHeadersJson = responseHeaders.Select(d =>
                string.Format("\"{0}\": {1}", d.Key, string.Join(",", d.Value)));
            return "{" + string.Join(",", responseHeadersJson) + "}";
        }
    }
}
