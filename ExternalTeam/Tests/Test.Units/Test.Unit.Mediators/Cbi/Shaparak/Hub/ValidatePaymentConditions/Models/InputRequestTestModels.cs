using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models
{
    public class InputRequestTest
    {
        public string TrackingNumber { get; set; }

        public int ActionType { get; set; }

        public string MainPersonType { get; set; }

        public string MainNationalId { get; set; }

        public int? AgentPersonType { get; set; }

        public string AgentNationalId { get; set; }

        public string Iban { get; set; }

        public long Amount { get; set; }

        public int PaymentInstrumentType { get; set; }

        public string PaymentInstrumentId { get; set; }

        public List<SignerInputRequestTest> Signers { get; set; }

        public int Localization { get; set; }

        public string CellphoneNumber { get; set; }

        public string AccessAddress { get; set; }
    }
}
