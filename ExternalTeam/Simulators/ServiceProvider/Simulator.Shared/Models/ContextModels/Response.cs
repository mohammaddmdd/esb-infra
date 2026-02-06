using Microsoft.AspNetCore.Http;

namespace Simulator.Shared.Models.ContextModels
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
