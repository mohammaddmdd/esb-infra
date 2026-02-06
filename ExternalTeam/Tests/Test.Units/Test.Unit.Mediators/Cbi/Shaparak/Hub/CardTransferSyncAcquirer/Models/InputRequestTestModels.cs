using System;
using System.Net;
using System.Linq;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Shared;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardTransferSyncAcquirer.Models
{
    public class InputRequestTest
    {
        public string TransactionId { get; set; }
        public string CardId { get; set; }
        public string DestinationPAN { get; set; }
        public long Amount { get; set; }
        public string Pin { get; set; }
        public string Cvv2 { get; set; }
        public string ExpierDate { get; set; }
        public string SpecialNumber { get; set; }
        public string ApprovalCode { get; set; }
        public string SourceAddress { get; set; }
        public LanguageEnumTest? Localization { get; set; }
        public string AcceptorCode { get; set; }
        public string TerminalNumber { get; set; }
        public ReqTerminalTypeTest? TerminalType { get; set; }
        public bool AutoVerify { get; set; }
        public int SecurityControl { get; set; }
        public bool IsBadRequest()
        {
            if (Localization == null ||
                TerminalType == null ||
                !Enum.IsDefined(typeof(LanguageEnumTest), Localization) ||
                !Enum.IsDefined(typeof(ReqTerminalTypeTest), TerminalType) ||
                (TransactionId?.Length < 8 || TransactionId?.Length > 64) ||
                (!new[] { 0, 1, 2 }.Contains(SecurityControl) ||
                 (CardId?.Length < 16 || CardId?.Length > 19) ||
                 (DestinationPAN?.Length < 16 || DestinationPAN?.Length > 19) ||
                 (Amount <= 0 || Amount.ToSafeString().Length > 12) ||
                 (SecurityControl == 0 && ((Pin?.Length < 5 || Pin?.Length > 512) || (Cvv2?.Length < 3 || Cvv2?.Length > 512))) ||
                 (ExpierDate?.Length != 4 || ExpierDate.ToSafeInt() == 0) ||
                 (!string.IsNullOrEmpty(SpecialNumber) && (SpecialNumber?.Length < 1 || SpecialNumber?.Length > 30)) ||
                 (ApprovalCode?.Length < 8 || ApprovalCode?.Length > 64) ||
                 (SourceAddress?.Length < 5 || SourceAddress?.Length > 64) ||
                 (SourceAddress == null || !IPAddress.TryParse(SourceAddress, out _) || (SourceAddress.Contains(".") && (SourceAddress.Length - SourceAddress.Replace(".", "").Length) != 3)) ||
                 (AcceptorCode?.Length != 15) ||
                 (TerminalNumber?.Length != 8)))
                return true;

            return false;
        }
    }
}
