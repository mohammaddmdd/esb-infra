using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Models
{
    public class ResultDataModelTest
    {
        public string Count { get; set; }
        public List<ResultData> SearchGroupSatna { get; set; }

        public class ResultData
        {
            public string UserReferenceNumber { get; set; }
            public string Amount { get; set; }
            public string DestinationIban { get; set; }
            public string TransactionId { get; set; }
            public string StatusValue { get; set; }
            public bool IsSuccess { get; set; }
            public string TransactionCode { get; set; }
        }
    }
}