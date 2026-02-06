using System.Collections.Generic;

namespace Mediator.Ex.Chakad.CgwNotify.Order.Models.SubModels
{
    public class ChequeIssueInput : IInputRequest
    {
        public string SerialNo { get; set; }

        public string SeriesNo { get; set; }

        public string FromIban { get; set; }

        public string Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public string ToIban { get; set; }

        public string BrancheCode { get; set; }

        public string ChequeType { get; set; }

        public string ChequeMedia { get; set; }

        public string Currency { get; set; }

        public string Reason { get; set; }

        public string SayadId { get; set; }

        public List<AccountOwner> AccountOwners { get; set; }

        public List<Signers> Signers { get; set; }

        public List<Receiver> Receivers { get; set; }
    }
}
