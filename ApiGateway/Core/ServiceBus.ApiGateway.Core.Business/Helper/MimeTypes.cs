using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public static class MimeTypes
    {
        public static class Application
        {
            public const string Json = "application/json";
            public const string Xml = "application/xml";
            public const string Urlencoded = "application/x-www-form-urlencoded";
            public const string Zip = "application/zip";
        }
        public static class Text
        {
            public const string Html = "text/html";
            public const string Plain = "text/plain";
            public const string Xml = "text/xml";
        }
    }
}
