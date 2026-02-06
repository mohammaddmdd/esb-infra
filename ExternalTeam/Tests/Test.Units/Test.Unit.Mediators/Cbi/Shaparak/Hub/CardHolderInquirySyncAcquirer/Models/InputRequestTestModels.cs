using System;
using System.Net;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Shared;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Models
{
    public class InputRequestTest
    {        
        public string TransactionId { get; set; }
        
        public string CardId { get; set; }
        
        public string DestinationPAN { get; set; }
        
        public long Amount { get; set; }
        
        public string SpecialNumber { get; set; }
        
        public string SourceAddress { get; set; }
        
        public LanguageEnum? Localization { get; set; }
        
        public string AcceptorCode { get; set; }
        
        public string TerminalNumber { get; set; }
        
        public ReqTerminalType? TerminalType { get; set; }

        public bool IsBadRequest()
        {
            if (Localization == null ||
                TerminalType == null ||
                !Enum.IsDefined(typeof(LanguageEnum), Localization) ||
                !Enum.IsDefined(typeof(ReqTerminalType), TerminalType) ||
                (TransactionId?.Length < 8 || TransactionId?.Length > 64) ||
                (CardId?.Length < 16 || CardId?.Length > 19) ||
                (DestinationPAN?.Length < 16 || DestinationPAN?.Length > 19) ||
                (Amount <= 0 || Amount.ToSafeString().Length > 12) ||
                (!string.IsNullOrEmpty(SpecialNumber) && (SpecialNumber?.Length < 1 || SpecialNumber?.Length > 30)) ||
                (SourceAddress?.Length < 5 || SourceAddress?.Length > 64) ||
                (SourceAddress == null || !IPAddress.TryParse(SourceAddress, out _) || (SourceAddress.Contains(".") && (SourceAddress.Length - SourceAddress.Replace(".", "").Length) != 3)) ||
                AcceptorCode?.Length != 15 ||
                TerminalNumber?.Length != 8
            )
                return true;

            return false;
        }
    }
}
