namespace Mediator.Proxy.Barat.Finalize.Models
{
    public class InputRequest
    {
        public string RequestId { get; set; }

        public string DataToBeSigned { get; set; }

        public string SignedPdf { get; set; }

        public string ClientInfo { get; set; }
    }
}
