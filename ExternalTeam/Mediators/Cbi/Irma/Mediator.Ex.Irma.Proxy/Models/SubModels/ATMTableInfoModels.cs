using System.Collections.Generic;

namespace Mediator.Ex.Irma.Proxy.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        public List<BaseIrmaTableInputRequest> BaseTerminal { get; set; }

        public List<BaseIrmaTableInputRequest> BaseNetwork { get; set; }

        public List<BaseIrmaTableInputRequest> BaseSoftware { get; set; }

        public List<BaseIrmaTableInputRequest> BaseCustomer { get; set; }

        public List<BaseIrmaTableInputRequest> BaseCustomerDetail { get; set; }

        public List<BaseIrmaTableInputRequest> BaseLocation { get; set; }

        public List<BaseIrmaTableInputRequest> BaseAgent { get; set; }

        public List<BaseIrmaTableInputRequest> BaseAgentComponent { get; set; }

        public List<BaseIrmaTableInputRequest> BaseAgentCustomer { get; set; }

        public List<BaseIrmaTableInputRequest> BaseAgentServiceStatus { get; set; }

        public List<BaseIrmaTableInputRequest> BaseAgentStatus { get; set; }

        public List<BaseIrmaTableInputRequest> CassetteCassette { get; set; }

        public List<BaseIrmaTableInputRequest> CassetteCassetteInfo { get; set; }

        public List<BaseIrmaTableInputRequest> ConfSFConfiguration { get; set; }

        public List<BaseIrmaTableInputRequest> EventLastPayment { get; set; }

        public List<BaseIrmaTableInputRequest> Problem { get; set; }

        public List<BaseIrmaTableInputRequest> RepTrapTransactionData { get; set; }
    }
}
