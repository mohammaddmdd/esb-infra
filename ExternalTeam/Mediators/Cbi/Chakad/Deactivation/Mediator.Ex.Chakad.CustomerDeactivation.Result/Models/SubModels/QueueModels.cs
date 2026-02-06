using System.Net;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Result.Models.SubModels
{
    public class QueueResponse
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ContentType { get; set; }
        public string Body { get; set; }
    }
}
