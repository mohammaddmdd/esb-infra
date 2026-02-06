namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models.SubModels
{
    public class ExtraData
    {
        public string TransactionCode { get; set; }

        public string DocumentNumber { get; set; }

        public long IdentityNumber { get; set; }

        public static ExtraData Set(string transactionCode, string documentNumber, long id)
        {
            return new ExtraData { 
                TransactionCode = transactionCode,
                DocumentNumber = documentNumber,
                IdentityNumber = id
            };
        }
    }
}
