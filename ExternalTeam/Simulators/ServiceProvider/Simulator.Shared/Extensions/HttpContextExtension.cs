using Microsoft.AspNetCore.Http;
using Simulator.Shared.Models.ContextModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Simulator.Shared.Extensions
{
    public static class HttpContextExtension
    {        
        public static string FillSoapActionHeaderIfEmpty(this RequestContext context, byte[] requestBodyBytes)
        {
            var action = "";
            try
            {
                action = context.Request.Headers["SOAPAction"];
                if (string.IsNullOrWhiteSpace(action) || action == "\"\"" && requestBodyBytes != null)
                {
                    using (var stream = new MemoryStream(requestBodyBytes))
                    {
                        if (requestBodyBytes.Length > 0)
                        {
                            var element = XElement.Load(stream);

                            if (element.Descendants().Any(n => n.Name.LocalName == "Header") && element.Descendants().Single(n => n.Name.LocalName == "Header").Elements()
                                    .Any(a => a.Name.LocalName == "Action"))
                                action = element.Descendants().Single(n => n.Name.LocalName == "Header").Elements()
                                    .First(a => a.Name.LocalName == "Action").Value.Split('/').Last();

                            if (string.IsNullOrWhiteSpace(action) || action == "\"\"")
                                action = element.Descendants().SingleOrDefault(n => n.Name.LocalName == "Body")?.Elements().First().Name.LocalName;
                        }                      
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return action;
        }
    }
}
