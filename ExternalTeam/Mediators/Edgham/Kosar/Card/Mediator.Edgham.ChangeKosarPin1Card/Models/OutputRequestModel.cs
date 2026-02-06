using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Edgham.ChangeKosarPin1Card.Models
{
    public class OutputRequestModel
    {
        public string CardNumber { get; set; }
        public string OldPin { get; set; }
        public string NewPin { get; set; }

        internal static string Set(string cardNumber, string oldPin, string newPin)
        {
            return new OutputRequestModel
            {
                CardNumber = cardNumber, NewPin = newPin, OldPin = oldPin
            }.ToJson();
        }
    }
}