namespace Mediator.Dgt.In.DepositInfoByCardNumber.CardInfo.Models
{
    public class OutputRequest
    {
        public string CardNumber { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest()
            {
                CardNumber = data.CardNumber
            };
        }
    }
}
