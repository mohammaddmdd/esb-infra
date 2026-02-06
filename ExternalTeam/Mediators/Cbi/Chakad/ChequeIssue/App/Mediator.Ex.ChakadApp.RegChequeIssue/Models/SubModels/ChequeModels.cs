namespace Mediator.Ex.ChakadApp.RegChequeIssue.Models.SubModels
{
    public class Cheque
    {        
        public List<InputReceiver> Receivers { get; set; }

        public List<InputAccountOwner> AccountOwners { get; set; }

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

        public string NotifKind { get; set; }

        public int SignTokenType { get; set; }

        public int SigningStatus { get; set; }

        public string SignerNationalCode { get; set; }

        public string SignerOrganizationNationalCode { get; set; }

        public string Owner { get; set; }

        public string Holder { get; set; }

        public string RequestId { get; set; }

        public string CertificateProfileTypeId { get; set; }

        public string ClientId { get; set; }        
    }
}
