using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Shared;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Models
{
    public class InputRequestTest
    {        
        public string TransactionId { get; set; }
        
        public string SourcePAN { get; set; }
        
        public string DestinationPAN { get; set; }
        
        public long Amount { get; set; }

        public string SpecialNumber { get; set; }
        
        public string SourceAddress { get; set; }
        
        public LanguageEnum? Localization { get; set; }
        
        public string AcceptorCode { get; set; }
        
        public string TerminalNumber { get; set; }
        
        public ReqTerminalType? TerminalType { get; set; }
        
        public string ClientMobileNumber { get; set; }

        public string ClientUserAgent { get; set; }

        public string ClientDeviceId { get; set; }

        public string ClientPlatform { get; set; }

        public string ClientEmail { get; set; }

        public string AppName { get; set; }        
    }
}
