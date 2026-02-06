using System.Collections.Generic;

namespace BTM.ApplicationService.Temp.Models.InputRequestModels
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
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

        public List<AccountOwners> AccountOwners { get; set; }

        public List<Signers> Signers { get; set; }

        public List<Receivers> Receivers { get; set; }

        public string NotifKind { get; set; }
    }

    public class AccountOwners
    {
        public string AccountOwnerName { get; set; }

        public string AccountOwnerIdCode { get; set; }

        public string AccountOwnerShahabId { get; set; }

        public string AccountOwnerIdentifierType { get; set; }
    }

    public class Signers
    {
        public string SignerName { get; set; }

        public string SignerIdCode { get; set; }

        public string SignerShahabId { get; set; }

        public bool? LegalStamp { get; set; }

        public bool? Signer { get; set; }

        public string SignerIdentifierType { get; set; }
    }

    public class Receivers
    {
        public string ReceiverName { get; set; }

        public string ReceiverIdCode { get; set; }

        public string ReceiverShahabId { get; set; }

        public string ReceiverIdentifierType { get; set; }
    }
}
