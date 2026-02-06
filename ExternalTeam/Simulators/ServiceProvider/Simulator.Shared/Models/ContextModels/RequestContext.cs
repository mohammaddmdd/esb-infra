using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Models.ContextModels
{
    public class RequestContext : IDisposable
    {
        public RequestContext(IHeaderDictionary requestHeaders, IHeaderDictionary responseHeaders, IServiceProvider serviceProvider)
        {
            Request = new IncomingRequest(this, requestHeaders, true);
            Response = new Response(responseHeaders);
            RequestServices = serviceProvider;

        }
        public IServiceProvider RequestServices { get; set; }
        public IncomingRequest Request { get; }
        public Response Response { get; }
        public IDictionary<object, object> Items { get; set; }
        public string TraceIdentifier { get; set; }

        internal Endpoint GetEndpoint()
        {
            if (this == null)
            {
                throw new ArgumentNullException(nameof(this.Request));
            }

            return new Endpoint();
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}