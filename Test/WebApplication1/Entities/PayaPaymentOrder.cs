using System.ComponentModel.DataAnnotations;
using System.IO;

namespace WebApplication1.Entities
{
    public class PayaPaymentOrder
    {
       
        public string  FileName { get; set; }
        public FileState FileState { get; set; }
        public string RequestId { get; set; }
        public string? MessageIdentification { get; set; }
        public string? CreationDateTime { get; set; }
        public string? NumberOfTransactions { get; set; }
        public string? TotalInterBankSettlementCcy { get; set; }
        public string? TotalInterBankSettlementText { get; set; }
        public string? InterBankSettlementDate { get; set; }
        public string? SettlementMethod { get; set; }
        public string? PaymentTypeServiceLevel { get; set; }


    }

    public enum FileState
    {
        init = 0,
        RecordsInserted =1 ,
        FailedRecordsInserted = 2
    }
}
