
namespace Mediator.Ex.Cbi.PodIbanInquiry.Order.Models
{
    public class OutputRequest
    {
        public string Sheba { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {
                Sheba = inputRequest.Iban
            };
        }
    }
}
