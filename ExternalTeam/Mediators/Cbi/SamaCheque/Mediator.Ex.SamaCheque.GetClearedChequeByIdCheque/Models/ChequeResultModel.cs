using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.SamaCheque.GetClearedChequeByIdCheque.Models
{
    public class ChequeResult
    {
        public decimal? Amount { get; set; }
        public int? BankCode { get; set; }
        public decimal? BouncedAmount { get; set; }
        public string BouncedBranchName { get; set; }
        public string BouncedDate { get; set; }
        public List<int?> BouncedReason { get; set; }
        public string BranchBounced { get; set; }
        public string BranchOrigin { get; set; }
        public int? ChannelKind { get; set; }
        public int? ClearedBank { get; set; }
        public string ClearedBranch { get; set; }
        public string ClearedBranchName { get; set; }
        public string ClearedDate { get; set; }
        public int? ClearedType { get; set; }
        public string CurrencyCode { get; set; }
        public decimal? CurrencyRate { get; set; }
        public string DeadlineDate { get; set; }
        public string IBAN { get; set; }
        public string LetterDate { get; set; }
        public string LetterNumber { get; set; }
        public string OriginBranchName { get; set; }
        public string Serial { get; set; }

        internal static ChequeResult Set(Cheque response)
        {
            if (response == null) return null;
            return new ChequeResult
            {
                Amount = response.Amount?.ToSafeDecimal()??null,
                BankCode = response.BankCode?.ToSafeInt()??null,
                BouncedAmount =response.BouncedAmount?.ToSafeDecimal()??null,
                BouncedBranchName = response.BouncedBranchName,
                BouncedDate = response.BouncedDate,
                BouncedReason =response.BouncedReason?.Int,
                BranchBounced = response.BranchBounced,
                BranchOrigin = response.BranchOrigin,
                ChannelKind =response.ChannelKind?.ToSafeInt()??null,
                ClearedBank = response.ClearedBank?.ToSafeInt() ?? null,
                ClearedBranch = response.ClearedBranch,
                ClearedBranchName = response.ClearedBranchName,
                ClearedDate = response.ClearedDate,
                ClearedType = response.ClearedType?.ToSafeInt() ?? null,
                CurrencyCode = response.CurrencyCode,
                CurrencyRate = response.CurrencyRate?.ToSafeDecimal() ?? null,
                DeadlineDate = response.DeadlineDate,
                IBAN = response.IBAN,
                LetterDate = response.LetterDate,
                LetterNumber = response.LetterNumber,
                OriginBranchName = response.OriginBranchName,
                Serial = response.Serial?.Trim()
            };
        }
    }
}