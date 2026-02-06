using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters
{
    [Serializable]
    public class EdghamTransactionReportFilter
    {
        public DateTime FromDateTime { get; set; }
        public DateTime ToDateTime { get; set; }
        public int ClientId { get; set; }
        public bool BypassTrxDate { get; set; } = false;
    }
}
