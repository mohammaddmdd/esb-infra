using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels
{
    public class SearchCustomerByNumberResultsDataTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public SearchCustomerByNumberResultDataTest ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class SearchCustomerByNumberResultDataTest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Shahab { get; set; }
        public string NationalCode { get; set; }
        public string CustomerType { get; set; }
    }
}
