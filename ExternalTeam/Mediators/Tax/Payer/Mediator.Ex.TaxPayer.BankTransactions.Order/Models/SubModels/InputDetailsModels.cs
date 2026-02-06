
using System.Collections.Generic;

namespace Mediator.Ex.TaxPayer.BankTransactions.Order.Models.SubModels
{
    public class InputDetailBase
    {
        public long TotalCount { get; set; }
    }

    public class InputDetail: InputDetailBase
    {        
        public List<ReportResponse> Report { get; set; }
    }
}
