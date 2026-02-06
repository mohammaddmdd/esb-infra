using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeIssue.Callback.Shared;

namespace Mediator.Ex.Chakad.ChequeIssue.Callback.Models.SubModels
{
    public class InputCheque
    {
        public List<InputAccountOwner> AccountOwners { get; set; }

        public List<InputReceiver> Receivers { get; set; }

        public List<InputSigner> Signers { get; set; }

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

        public NotifyKind NotifKind { get; set; }

        public string UserRequestId { get; set; }
    }
}
