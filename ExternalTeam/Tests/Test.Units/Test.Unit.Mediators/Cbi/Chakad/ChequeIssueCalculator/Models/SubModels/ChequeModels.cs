using System.Linq;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels
{
    public class OutputChequeTest
    {
        public List<OutputAccountOwnerTest> AccountOwners { get; set; }

        public List<OutputReceiverTest> Receivers { get; set; }

        public List<OutputSignerTest> Signers { get; set; }

        public List<OutputGuarantorTest> Guarantors { get; set; }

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

        public static OutputChequeTest Set(InputRequestTest inputRequest, List<OutputAccountOwnerTest> accountOwners, List<OutputSignerTest> signers)
        {
            if (inputRequest == null)
                return null;

            return new OutputChequeTest()
            {
                Amount = inputRequest.Amount,
                DueDate = inputRequest.DueDate,
                Description = inputRequest.Description,
                AccountOwners = accountOwners,
                Signers = signers,
                BankCode = inputRequest.BankCode,
                BranchCode = inputRequest.BranchCode,
                ChequeMedia = inputRequest.ChequeMedia,
                Currency = inputRequest.Currency,
                ChequeType = inputRequest.ChequeType,
                FromIban = inputRequest.FromIban,
                Guarantors = inputRequest.Guarantors != null && inputRequest.Guarantors.Any() ? inputRequest.Guarantors.Select(OutputGuarantorTest.Set).ToList() : null,
                Reason = inputRequest.Reason,
                SayadId = inputRequest.SayadId,
                SerialNo = inputRequest.SerialNo,
                SeriesNo = inputRequest.SeriesNo,
                ToIban = inputRequest.ToIban,
                Receivers = inputRequest.Receivers != null && inputRequest.Receivers.Any() ? inputRequest.Receivers.Select(OutputReceiverTest.Set).ToList() : null
            };
        }
    }
}
