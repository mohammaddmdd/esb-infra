using System.Net;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models.SubModels
{
    public class QueueResponseTest
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ContentType { get; set; }
        public string Body { get; set; }
    }
}
