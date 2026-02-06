using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System.Collections.Generic;

namespace BTM.Domain.ChakadTransactions
{
    public class ChakadActivationTransaction: BaseTransactionModel
    {
        public string MobileNumber { get; set; }

        public string ShahabId { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ChallengeCode { get; set; }

        public string ActivationTicketId { get; set; }

        public string ErrorCode { get; set; }

        public virtual List<ChakadCustomerDetail> ChakadCustomerDetails { get; set; }
    }
}
