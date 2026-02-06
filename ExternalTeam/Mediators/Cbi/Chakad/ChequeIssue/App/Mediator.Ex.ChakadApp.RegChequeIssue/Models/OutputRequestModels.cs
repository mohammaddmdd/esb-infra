using Mediator.Ex.ChakadApp.RegChequeIssue.Models.SubModels;

namespace Mediator.Ex.ChakadApp.RegChequeIssue.Models
{
    public class OutputRequest
    {
        public List<OutputAccountOwner> AccountOwners { get; set; }

        public List<OutputReceiver> Receivers { get; set; }

        public List<OutputSigner> ChakadSigners { get; set; }

        public List<OutputGuarantor> Guarantors { get; set; }

        public List<Signers> SSOSigners { get; set; }

        public int? MinimumRequiredSigner { get; set; }

        public bool? Notify { get; set; }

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

        public string SamCode { get; set; }

        public int ChequeType { get; set; }

        public int ChequeMedia { get; set; }

        public int Currency { get; set; }

        public string Reason { get; set; }

        public string Owner { get; set; }

        public string Holder { get; set; }

        public string CertificateProfileTypeId { get; set; }

        public string ClientId { get; set; }

        public string RequestId { get; set; }

        public string TrackingCode { get; set; }

        public string CertificateAlias { get; set; }

        public int SigningStatus { get; set; }

        public int SignTokenType { get; set; }

        public string EsbRequestHeaders { get; set; }

        public string NotifKind { get; set; }

        public string SignerShahabId { get; set; }

        public int TokenType { get; set; }

        public string SignerOrganizationShahabId { get; set; }

        public string SignDate { get; set; }

        public string PaymentId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, InputRequestModern body, string headers, string requestId)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {
                Amount = inputRequest.Cheque.Amount,
                DueDate = inputRequest.Cheque.DueDate,
                Description = inputRequest.Cheque.Description,
                AccountOwners = inputRequest.Cheque.AccountOwners != null && inputRequest.Cheque.AccountOwners.Count != 0 ? inputRequest.Cheque.AccountOwners.Select(OutputAccountOwner.Set).ToList() : null,
                Receivers = inputRequest.Cheque.Receivers != null && inputRequest.Cheque.Receivers.Count != 0 ? inputRequest.Cheque.Receivers.Select(OutputReceiver.Set).ToList() : null,
                ChakadSigners = inputRequest.Cheque.Signers != null && inputRequest.Cheque.Signers.Count != 0 ? inputRequest.Cheque.Signers.Select(OutputSigner.Set).ToList() : null,
                SSOSigners = body.Signers,
                MinimumRequiredSigner = body.MinimumRequiredSigner,
                Notify = body.Notify,
                PaymentId = body.PaymentId,
                Guarantors = inputRequest.Cheque.Guarantors != null && inputRequest.Cheque.Guarantors.Count != 0 ? inputRequest.Cheque.Guarantors.Select(OutputGuarantor.Set).ToList() : null,
                BankCode = inputRequest.Cheque.BankCode,
                BranchCode = body.BranchCode,
                SamCode = inputRequest.Cheque.BranchCode,
                ChequeMedia = inputRequest.Cheque.ChequeMedia,
                Currency = inputRequest.Cheque.Currency,
                ChequeType = inputRequest.Cheque.ChequeType,
                FromIban = inputRequest.Cheque.FromIban,
                Reason = inputRequest.Cheque.Reason,
                SayadId = inputRequest.Cheque.SayadId,
                SerialNo = inputRequest.Cheque.SerialNo,
                SeriesNo = inputRequest.Cheque.SeriesNo,
                ToIban = inputRequest.Cheque.ToIban,
                NotifKind = inputRequest.Cheque.NotifKind,
                ClientId = inputRequest.Cheque.ClientId,
                Holder = inputRequest.Cheque.Holder,
                Owner = inputRequest.Cheque.Owner,
                RequestId = inputRequest.Cheque.RequestId,
                SignTokenType = inputRequest.Cheque.SignTokenType,
                EsbRequestHeaders = headers,
                CertificateProfileTypeId = inputRequest.Cheque.CertificateProfileTypeId,
                TrackingCode = $"{inputRequest.Cheque.SayadId}-{requestId}",
                CertificateAlias = null,
                //---
                SigningStatus = inputRequest.Sign.SigningStatus,
                SignerShahabId = inputRequest.Sign.SignerShahabId,
                TokenType = inputRequest.Sign.TokenType,
                SignerOrganizationShahabId = inputRequest.Sign.SignerOrganizationShahabId,
                SignDate = inputRequest.Sign.SignDate,
            };
        }
    }

    public class ChakadOutputRequest
    {
        public string Kind { get; set; }

        public string TransactionId { get; set; }

        public string Body { get; set; }

        public ClientData ClientData { get; set; }

        public string IpAddress { get; set; }

        public string AccessToken { get; set; }

        public static ChakadOutputRequest Create(string strInputRequest, string kind, ClientData clientData, string ipAddress, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(strInputRequest) || string.IsNullOrWhiteSpace(kind))
                return null;

            return new ChakadOutputRequest
            {
                Kind = kind,

                Body = strInputRequest,
                ClientData = clientData,
                IpAddress = ipAddress,
                AccessToken = accessToken
            };
        }
    }
}