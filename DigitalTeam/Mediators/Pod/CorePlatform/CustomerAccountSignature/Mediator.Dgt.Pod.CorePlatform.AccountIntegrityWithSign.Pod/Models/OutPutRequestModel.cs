namespace Mediator.Dgt.Pod.CorePlatform.AccountIntegrityWithSign.Pod.Models
{
    public class OutPutRequest
    {

        public string DepositNumber { get; set; }

        public string DepositIban { get; set; }

        public decimal? Amount { get; set; }


        public static OutPutRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutPutRequest()
            {
                DepositIban = data.Iban,
                DepositNumber = data.DepositNumber,
                Amount = data.Amount
            };
        }

    }
}
