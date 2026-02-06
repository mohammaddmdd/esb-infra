using Simulator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using HttpMethod = Simulator.Shared.Enums.HttpMethod;

namespace Simulator.Shared.Models
{
    public class RequestSpec
    {
        public string Path { get; set; }
        public string Body { get; set; }
        public string QueryString { get; set; }
        public string SoapAction { get; set; }
        public HttpMethod HttpMethod { get; set; }

        public static RequestSpec Set(string path, string soapAction, HttpMethod method, string body = null, string queryString = null)
        {
            return new RequestSpec()
            {
                Path = path,
                SoapAction = soapAction,
                HttpMethod = method,
                Body = body,
                QueryString = queryString
            };
        }
    }
}
