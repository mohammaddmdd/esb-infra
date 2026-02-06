
namespace Mediator.Pol.PolDebtorTransactionReport.Models
{
    public class Transaction
    {
        public string CustomerNumber { get; set; }
        public string DepositNumber { get; set; }
        public string IBAN { get; set; }
        public string DestIBAN { get; set; }
        public string DebtorName { get; set; }
        public string CreditorName { get; set; }
        public double OriginalAmount { get; set; }
        public double Amount { get; set; }
        public double OriginalFeeAmount { get; set; }
        public double FeeAmount { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public int State { get; set; }
        public int TerminalType { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransactionIdentification { get; set; }
        public string OrigTransactionIdentification { get; set; }
        public int TransactionType { get; set; }
        public string Description { get; set; }
        public static Transaction Set(PolDebtorTransactionReportServiceVO response)
        {
            if (response == null)
                return null;
            return new Transaction
            {
                CustomerNumber = response.CustomerNumber,
                DepositNumber = response.DepositNumber,
                IBAN = response.IBAN,
                DestIBAN = response.DestIBAN,
                DebtorName = response.DebtorName,
                CreditorName = response.CreditorName,
                OriginalAmount = response.OriginalAmount,
                Amount = response.Amount,
                OriginalFeeAmount = response.OriginalFeeAmount,
                FeeAmount = response.FeeAmount,
                Date = response.Date,
                Time = response.Time,
                State = response.State,
                TerminalType = response.TerminalType,
                ReferenceNumber = response.ReferenceNumber,
                TransactionIdentification = response.TransactionIdentification,
                OrigTransactionIdentification = response.OrigtransactionIdentification,
                TransactionType = response.TransactionType,
                Description = response.Description
            };
        }
    }
}
