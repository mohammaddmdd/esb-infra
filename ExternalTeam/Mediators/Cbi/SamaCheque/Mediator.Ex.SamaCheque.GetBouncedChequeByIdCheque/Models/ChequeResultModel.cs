using System.Collections.Generic;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Models
{
    public class ChequeResult
    {
        public decimal? Amount { get; set; }
        public int? BankCode { get; set; }
        public decimal? BouncedAmount { get; set; }
        public string BouncedDate { get; set; }
        public List<int?> BouncedReason { get; set; }
        public string BranchBounced { get; set; }
        public string BranchOrigin { get; set; }
        public int? ChannelKind { get; set; }
        public string CurrencyCode { get; set; }
        public decimal? CurrencyRate { get; set; }
        public string DeadlineDate { get; set; }
        public string IBAN { get; set; }
        public string Serial { get; set; }
        public string LetterDate { get; set; }
        public string LetterNumber { get; set; }
        public string BouncedBranchName { get; set; }
        public long? IdCheque { get; set; }
        public string OriginBranchName { get; set; }

        internal static ChequeResult Set(Cheque response)
        {
            if (response == null)
                return null;

            return new ChequeResult
            {
                Amount = response.Amount?.ToSafeDecimal() ?? null,
                BankCode = response.BankCode?.ToSafeInt() ?? null,
                BouncedAmount = response.BouncedAmount?.ToSafeDecimal() ?? null,
                BouncedDate = response.BouncedDate,
                BouncedReason = response.BouncedReason?.Int,
                BranchBounced = response.BranchBounced,
                BranchOrigin = response.BranchOrigin,
                ChannelKind = response.ChannelKind?.ToSafeInt() ?? null,
                CurrencyCode = response.CurrencyCode,
                CurrencyRate = response.CurrencyRate?.ToSafeDecimal() ?? null,
                DeadlineDate = response.DeadlineDate,
                IBAN = response.IBAN,
                Serial =response.Serial?.Trim(),
                LetterDate = response.LetterDate,
                LetterNumber = response.LetterNumber,
                BouncedBranchName = response.BouncedBranchName,
                IdCheque = response.IdCheque?.ToSafeLong() ?? null,
                OriginBranchName = response.OriginBranchName
            };
        }
    }
}
