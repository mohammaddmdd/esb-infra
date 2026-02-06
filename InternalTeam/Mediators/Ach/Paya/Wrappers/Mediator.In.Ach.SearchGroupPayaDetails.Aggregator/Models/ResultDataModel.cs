using System.Collections.Generic;

namespace Mediator.In.Ach.SearchGroupPayaDetails.Aggregator.Models
{
    public class ResultDataModel
    {
        public List<ResultSearchGroupPaya> SearchGroupPaya { get; set; }
    }

    public class ResultSearchGroupPaya
    {
        public string EndNew { get; set; }
        public string Amount { get; set; }
        public string DestinationIban { get; set; }
        public string TransactionId { get; set; }
        public string NewFormatState { get; set; }
        public string IsSuccess { get; set; }
        public string SrcTMBillNumber { get; set; }
    }
}