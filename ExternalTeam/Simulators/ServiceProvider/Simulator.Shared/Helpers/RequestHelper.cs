using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Http;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models.ContextModels;

namespace Simulator.Shared.Helpers
{
    public class RequestHelper : IRequestHelper
    {
        public string ExtractQueryString(RequestContext httpContext)
        {
            if (httpContext.Request.QueryString.HasValue && !string.IsNullOrWhiteSpace(httpContext.Request.QueryString.Value))
                return httpContext.Request.QueryString.Value;
            return string.Empty;
        }

        public string ExtractSoapAction(RequestContext httpContext, string body)
        {
            return httpContext.FillSoapActionHeaderIfEmpty(Encoding.UTF8.GetBytes(body));
        }

        public async Task<string> ExtractRequestBody(RequestContext httpContext)
        {
            string rawData = string.Empty;
            if (httpContext.Request.Body != null && httpContext.Request.Body.Any())
            {
                var stream = new MemoryStream(httpContext.Request.Body);
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    rawData = (await reader.ReadToEndAsync());

                    if (httpContext?.Request?.ContentType != null && httpContext.Request.ContentType.Contains("application/x-www-form-urlencoded", System.StringComparison.OrdinalIgnoreCase))
                        rawData = HttpUtility.UrlDecode(rawData).RemoveExtraCharacter();
                }
            }

            return rawData;
        }
    }
}