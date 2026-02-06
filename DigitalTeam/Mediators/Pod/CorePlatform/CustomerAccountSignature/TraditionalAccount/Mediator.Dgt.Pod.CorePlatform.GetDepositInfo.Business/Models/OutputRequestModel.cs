namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Business.Models
{
    public class OutputRequest
    {

        public string Iban { get; set; }

        public string DepositNumber { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest()
            {
               DepositNumber = data.DepositNumber,
               Iban= data.DepositIban
            };
        }
    }
}
