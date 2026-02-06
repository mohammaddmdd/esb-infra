using Mediator.Ex.Chakad.ChequeIssue.Calculator.Models.SubModels;
using Mediator.Ex.Chakad.ChequeIssue.Calculator.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Ex.Chakad.ChequeIssue.Calculator.Models
{
    public class InputRequest
    {
        public List<string> AccountOwnersNationalCode { get; set; }

        public List<InputReceiver> Receivers { get; set; }

        public List<InputSigner> SignersNationalCodelist { get; set; }

        public List<InputGuarantor> Guarantors { get; set; }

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

        public string ClientId { get; set; }

        public string PaymentId { get; set; }

        public bool IsPod { get; set; }

        public NotifKind NotifKind { get; set; }

        public int? MinimumRequiredSigner { get; set; }

        public bool? Notify { get; set; }
    }

    public class InputSearchCustomerByNumber
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public List<SearchCustomerByNumberResultsData> ResultData { get; set; }
    }

    public class InputGetSamCodeWithBranch
    {
        public GetSamCodeWithBranchResultData ResultData { get; set; }
    }    
}
