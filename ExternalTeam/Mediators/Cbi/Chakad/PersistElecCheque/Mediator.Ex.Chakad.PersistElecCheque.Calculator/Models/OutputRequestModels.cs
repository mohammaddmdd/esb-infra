using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Chakad.PersistElecCheque.Calculator.Shared;
using Mediator.Ex.Chakad.PersistElecCheque.Calculator.Models.SubModels;

namespace Mediator.Ex.Chakad.PersistElecCheque.Calculator.Models
{
    public class OutputRequest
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

        public List<AccountOwnerOutput> AccountOwners { get; set; }

        public List<SignerOutput> Signers { get; set; }

        public List<ReceiverOutput> Receivers { get; set; }

        public NotifKind NotifKind { get; set; }

        public static OutputRequest Set(ChequeIssueInput inputRequest)
        {
            if (inputRequest?.Cheque is null)
                return null;

            return new OutputRequest
            {
                SerialNo = inputRequest.Cheque.SerialNo,
                SeriesNo = inputRequest.Cheque.SeriesNo,
                FromIban = inputRequest.Cheque.FromIban,
                Amount = inputRequest.Cheque.Amount,
                DueDate = PersianDateTimeHelper.ParseShort(inputRequest.Cheque.DueDate).ToString("yyyy/MM/dd"),
                Description = inputRequest.Cheque.Description,
                ToIban = inputRequest.Cheque.ToIban,
                BrancheCode = inputRequest.Cheque.BranchCode,
                ChequeType = ((ChequeTypes)inputRequest.Cheque.ChequeType).ToSafeString(),
                ChequeMedia = ((ChequeMediaTypes)inputRequest.Cheque.ChequeMedia).ToSafeString(),
                Currency = inputRequest.Cheque.Currency,
                Reason = !string.IsNullOrWhiteSpace(inputRequest.Cheque?.Reason) ? $"PICHAK_{inputRequest.Cheque.Reason}" : string.Empty,
                SayadId = inputRequest.Cheque.SayadId,
                AccountOwners = inputRequest.Cheque.AccountOwners?.Any() == true ? inputRequest.Cheque.AccountOwners.Select(AccountOwnerOutput.Set).ToList() : null,
                Signers = inputRequest.Cheque.Signers?.Any() == true ? inputRequest.Cheque.Signers.Select(SignerOutput.Set).ToList() : null,
                Receivers = inputRequest.Cheque.Receivers?.Any() == true ? inputRequest.Cheque.Receivers.Select(ReceiverOutput.Set).ToList() : null,
                NotifKind = inputRequest.Cheque.NotifKind
            };
        }
    }
}
