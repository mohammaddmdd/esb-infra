namespace Mediator.Harim.GenerateOtpWithTreadChat.Order.Models
{
    public class OutputRequest
    {
        public string CardNumber { get; set; }
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;
            return new OutputRequest
            {
                CardNumber = inputRequest.CardNumber
            };
        }
    }
}
