using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Macna.CardInfo.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var output = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string,string> ("trace",inputRequest.Trace.ToSafeString()),
                new KeyValuePair<string,string> ("request_date",inputRequest.RequestDate),
                new KeyValuePair<string,string> ("macna_code",inputRequest.MacnaCode.ToSafeString()),
                new KeyValuePair<string,string> ("pan",inputRequest.Pan),
                new KeyValuePair<string,string> ("function_code",inputRequest.FunctionCode),
                new KeyValuePair<string,string> ("credit",inputRequest.Credit.ToSafeString()),
                new KeyValuePair<string,string> ("issue_date",inputRequest.IssueDate),
                new KeyValuePair<string,string> ("expiry_date",inputRequest.ExpiryDate),
            };

            return output;
        }
    }
}
