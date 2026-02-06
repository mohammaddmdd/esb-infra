using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models
{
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

        public int TokenType { get; set; }

        public string SignerNationalCode { get; set; }

        public string SignerOrganizationNationalCode { get; set; }

        public string Owner { get; set; }

        public string Holder { get; set; }

        public string RequestId { get; set; }

        public string CertificateProfileTypeId { get; set; }
    }
}
