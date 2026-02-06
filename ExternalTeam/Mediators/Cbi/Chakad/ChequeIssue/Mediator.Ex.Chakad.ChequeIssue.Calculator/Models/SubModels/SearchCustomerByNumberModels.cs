using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ChequeIssue.Calculator.Models.SubModels
{
    public class SearchCustomerByNumberResultsData
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public SearchCustomerByNumberResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }

    public class SearchCustomerByNumberResultData
    {
        public string Name { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Shahab { get; set; }

        public string NationalCode { get; set; }

        public string CustomerType { get; set; }
    }
}
