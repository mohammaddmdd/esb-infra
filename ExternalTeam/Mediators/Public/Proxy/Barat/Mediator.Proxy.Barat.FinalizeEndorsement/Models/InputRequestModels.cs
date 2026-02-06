

namespace Mediator.Proxy.Barat.FinalizeEndorsement.Models
{
    public class InputRequest
    {       
        public string RequestId { get; set; }

        public string DataToBeSigned { get; set; }

        public string SignedPdf { get; set; }

        public string ClientInfo { get; set; }
    }
}
