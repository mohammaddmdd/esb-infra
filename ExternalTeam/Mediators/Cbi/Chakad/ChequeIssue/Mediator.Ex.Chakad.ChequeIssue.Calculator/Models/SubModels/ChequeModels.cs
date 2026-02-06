using Mediator.Ex.Chakad.ChequeIssue.Calculator.Shared;

namespace Mediator.Ex.Chakad.ChequeIssue.Calculator.Models.SubModels
{
    public class OutputCheque
    {
        public List<OutputAccountOwner> AccountOwners { get; set; }

        public List<OutputReceiver> Receivers { get; set; }

        public List<OutputSigner> Signers { get; set; }

        public List<OutputGuarantor> Guarantors { get; set; }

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

        public NotifKind NotifKind { get; set; }

        public string ClientId { get; set; }

        //-----

        public string SignerNationalCode { get; set; }

        public string SignerOrganizationNationalCode { get; set; }

        public string Owner { get; set; }

        public string Holder { get; set; }

        public string RequestId { get; set; }

        public string UserRequestId { get; set; }

        public string CertificateProfileTypeId { get; set; }

        public static OutputCheque Set(InputRequest inputRequest, List<OutputAccountOwner> accountOwners, List<OutputSigner> signers, string samCode, string userRequestId)
        {
            if (inputRequest == null)
                return null;

            return new OutputCheque()
            {
                Amount = inputRequest.Amount,
                DueDate = inputRequest.DueDate,
                Description = inputRequest.Description,
                AccountOwners = accountOwners,
                Signers = signers,
                BankCode = inputRequest.BankCode,
                BranchCode = samCode,
                ChequeMedia = inputRequest.ChequeMedia,
                Currency = inputRequest.Currency,
                ChequeType = inputRequest.ChequeType,
                FromIban = inputRequest.FromIban,
                Guarantors = inputRequest.Guarantors != null && inputRequest.Guarantors.Any() ? inputRequest.Guarantors.Select(OutputGuarantor.Set).ToList() : null,
                Reason = inputRequest.Reason,
                SayadId = inputRequest.SayadId,
                SerialNo = inputRequest.SerialNo,
                SeriesNo = inputRequest.SeriesNo,
                ToIban = inputRequest.ToIban,
                Receivers = inputRequest.Receivers != null && inputRequest.Receivers.Any() ? inputRequest.Receivers.Select(OutputReceiver.Set).ToList() : null,
                ClientId = inputRequest.ClientId,
                Holder = inputRequest.Holder,
                CertificateProfileTypeId = inputRequest.CertificateProfileTypeId,
                Owner = inputRequest.Owner,
                RequestId = inputRequest.RequestId,
                SignerNationalCode = inputRequest.SignerNationalCode,
                SignerOrganizationNationalCode = inputRequest.SignerOrganizationNationalCode,
                NotifKind = inputRequest.NotifKind,
                UserRequestId = userRequestId,
            };
        }
    }
}
