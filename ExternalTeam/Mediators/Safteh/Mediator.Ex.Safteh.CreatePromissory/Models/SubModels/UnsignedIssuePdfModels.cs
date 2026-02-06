namespace Mediator.Ex.Safteh.CreatePromissory.Models.SubModels
{
    public class UnsignedIssuePdf
    {
        public string ClientInfo { get; set; }

        public string RequestId { get; set; }

        public static UnsignedIssuePdf Create(string clientInfo, string requestId)
        {
            if (string.IsNullOrWhiteSpace(clientInfo) || string.IsNullOrWhiteSpace(requestId))
                return null;

            return new UnsignedIssuePdf
            {
                ClientInfo = clientInfo,
                RequestId = requestId
            };
        }
    }
}
