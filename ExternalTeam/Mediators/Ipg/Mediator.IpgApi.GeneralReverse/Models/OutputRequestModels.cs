
namespace Mediator.IpgApi.GeneralReverse.Models
{
    public class OutputRequest
    {
        public string TransactionId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if(inputRequest == null) return null;

            return new OutputRequest
            {
                TransactionId = inputRequest.TransactionId
            };
        }
    }
}
