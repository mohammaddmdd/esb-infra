using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Models.SubModels
{
    public class InputChequeTest
    {
        public List<InputAccountOwnerTest> AccountOwners { get; set; }

        public List<InputReceiverTest> Receivers { get; set; }

        public List<InputSignerTest> Signers { get; set; }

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
    }
}
