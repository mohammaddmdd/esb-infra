using Microsoft.Extensions.Logging;
using Quartz.Util;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace IBMProxy.Queues.CBModels
{
    public class MQMsgHelper
    {

        //public static string GetRefId(string code, string body, ILogger logger)
        //{
        //    try
        //    {
        //        //var pattern = $"(?s)(?<=:20:).*?(?=:)";
        //        var pattern = $"(?s)(?<=:{code}:).*?(?=:)";
        //        Regex rg = new Regex(pattern);
        //        MatchCollection matchedAuthors = rg.Matches(body);

        //        return matchedAuthors[0].Value.Trim();
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError(ex, $"err finding refId in msg body. msg: {ex.Message}");
        //        return "";
        //    }
        //}

        public static bool SafeContains(string code, XDocument body, ILogger logger)
        {
            try
            {
                if(body.Descendants(code).Any())
                    return true;

            }
            catch (Exception ex)
            {
				logger.LogError(ex, $"err finding code : {code} in msg body. msg: {ex.Message}");
			}
            return false;
        }

        public static bool IsInESBCodes(string body, ILogger logger, List<string> validCodes)
        {
            var bodyAsDoc = XDocument.Parse(body);
            foreach (var code in validCodes) 
            {
                if (SafeContains(code, bodyAsDoc, logger))
                    return true;
            };

            return false;

		}
    }
}
