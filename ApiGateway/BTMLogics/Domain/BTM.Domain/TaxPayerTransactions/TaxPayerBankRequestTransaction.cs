
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System.Collections.Generic;

namespace BTM.Domain.TaxPayerTransactions
{
    public class TaxPayerBankRequestTransaction : BaseTransactionModel
    {
        public long? BatchSize { get; set; }
        public string NotificationDate { get; set; }
        public string DueDate { get; set; }
        public virtual List<TaxPayerBankRequestDetail> TaxPayerBankRequestDetails { get; set; }
    }
}
