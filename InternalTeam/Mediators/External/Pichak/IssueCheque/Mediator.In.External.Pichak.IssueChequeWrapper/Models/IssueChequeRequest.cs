using System.Collections.Generic;

namespace Mediator.In.External.Pichak.IssueChequeWrapper.Models
{
    public class IssueChequeRequest
    {
        public int ChequeType { get; set; }
        public int ChequeMedia { get; set; }
        public List<Iteam> AccountOwners { get; set; }
        public List<SignerItem> Signers { get; set; }
        public string BankCode { get; set; }
        public string IdentificationNumber { get; set; }
        public List<Iteam> Receivers { get; set; }
        public List<string> IdentificationNumbersigners { get; set; }
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public long Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string ToIban { get; set; }
        public string FromIban { get; set; }
        public string Reason { get; set; }
    }
}
