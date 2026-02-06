using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Net;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models
{
    public class InputQueueTest
    {
        public HttpStatusCode StatusCode { get; set; }
        public string ContentType { get; set; }
        public string Body { get; set; }
    }

    public class InputRequestTest
    {
        public List<string> AccountOwnersNationalCode { get; set; }

        public List<InputReceiverTest> Receivers { get; set; }

        public List<InputSignerTest> SignersNationalCodelist { get; set; }

        public List<InputGuarantorTest> Guarantors { get; set; }

        public string SayadId { get; set; }

        public string SerialNo { get; set; }

        public string SeriesNo { get; set; }

        public string FromIban { get; set; }

        public long Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public string ToIban { get; set; }

        public string BankCode { get; set; }

        public string BranchCode { get; set; }

        public int ChequeType { get; set; }

        public int ChequeMedia { get; set; }

        public int Currency { get; set; }

        public string Reason { get; set; }

        public int SignTokenType { get; set; }

        public int SigningStatus { get; set; }

        public string SignerNationalCode { get; set; }

        public string SignerOrganizationNationalCode { get; set; }

        public string Owner { get; set; }

        public string Holder { get; set; }

        public string RequestId { get; set; }

        public string CertificateProfileTypeId { get; set; }
    }

    public class InputSearchCustomerByNumberTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public List<SearchCustomerByNumberResultsDataTest> ResultData { get; set; }
    }
}
