
namespace Mediator.Ex.Safteh.UnsignedIssuePdf.Calculate.Models
{
    public class OutputRequest
    {
        public string ClientInfo { get; set; }

        public string RequestId { get; set; }

        public static OutputRequest Create(string clientInfo, string requestId)
        {
            if (string.IsNullOrWhiteSpace(clientInfo) || string.IsNullOrWhiteSpace(requestId))
                return null;

            return new OutputRequest
            {
                ClientInfo = clientInfo,
                RequestId = requestId
            };
        }
    }
}
