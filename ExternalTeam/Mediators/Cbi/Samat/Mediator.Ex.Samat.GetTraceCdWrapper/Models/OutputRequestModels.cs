
namespace Mediator.Ex.Samat.GetTraceCdWrapper.Models
{
    public class OutputRequest
    {
        public string Kind { get; set; }

        public string TransactionId { get; set; }

        public string Body { get; set; }

        //public ClientData ClientData { get; set; }

        public string IpAddress { get; set; }

        public string AccessToken { get; set; }        

        public static OutputRequest Create(string strInputRequest, string kind)
        {
            if (string.IsNullOrWhiteSpace(strInputRequest) || string.IsNullOrWhiteSpace(kind))
                return null;

            return new OutputRequest
            {
                Kind = kind,
                //TransactionId = inputRequest?.TransactionId,
                Body = strInputRequest,
                //ClientData = clientData,
                //IpAddress = ipAddress,
                //AccessToken = accessToken                
            };
        }
    }
}
