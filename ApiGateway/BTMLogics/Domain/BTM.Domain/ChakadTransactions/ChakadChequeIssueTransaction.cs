using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System.Collections.Generic;

namespace BTM.Domain.ChakadTransactions
{
    public class ChakadChequeIssueTransaction: BaseTransactionModel
    {       
        public string SayadId { get; set; }
     
        public string SerialNo { get; set; }

        public string SeriesNo { get; set; }

        public string FromIban { get; set; }

        public long? Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public string ToIban { get; set; }

        public string BranchCode { get; set; }

        public int? ChequeType { get; set; }

        public int? ChequeMedia { get; set; }

        public int? Currency { get; set; }

        public string Reason { get; set; }

        public string ErrorCode { get; set; }

        public virtual List<ChakadCustomerDetail> ChakadCustomerDetails { get; set; }

        public string UserRequestId { get; set; }
    }
}
