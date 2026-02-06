using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sitaad.Gomrok.WS94.Models
{
    public class InputRequest
    {
        public string BankGuaranteeNo { get; set; }

        public string ExpirationDate { get; set; }

        public string PayeeAccountNumber { get; set; }

        public string GuarantorNationalNo { get; set; }

        public double GuaranteeAmount { get; set; }

        public string UniqueSEPAMNumber { get; set; }

        public string IssuingBankGuaranteeSerialNumber { get; set; }
    }
}
