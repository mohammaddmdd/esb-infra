using Microsoft.AspNetCore.Http;

namespace Simulator.Shared.Models.ContextModels
{
    public class IncomingRequest
    {
        public IncomingRequest(RequestContext requestContext, IHeaderDictionary headers, bool hasFormContentType)
        {
            RequestContext = requestContext;
            Headers = headers;
            HasFormContentType = hasFormContentType;
        }

        public RequestContext RequestContext { get; }

        public string Method { get; set; }

        public string Scheme { get; set; }
        public bool IsHttps { get; set; }
        public HostString Host { get; set; }
        public PathString PathBase { get; set; }
        public string Path { get; set; }
        public QueryString QueryString { get; set; }
        public IQueryCollection Query { get; set; }
        public string Protocol { get; set; }
        public IHeaderDictionary Headers { get; }
        public string ContentType { get; set; }
        public byte[] Body { get; set; }
        public bool HasFormContentType { get; }     
    }
}
