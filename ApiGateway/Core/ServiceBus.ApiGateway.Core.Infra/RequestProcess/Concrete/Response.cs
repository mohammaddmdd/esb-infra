using Microsoft.AspNetCore.Http;
using System.IO;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete
{
    public class Response
    {
        public Response(IHeaderDictionary headerDictionary)
        {
            Headers = headerDictionary; 
        }
        public int StatusCode { get; set; }
        public IHeaderDictionary Headers { get; }
        public byte[] Body { get; set; }
        public string ContentType { get; set; }
        public long ContentLength { get; set; }
    }

}
