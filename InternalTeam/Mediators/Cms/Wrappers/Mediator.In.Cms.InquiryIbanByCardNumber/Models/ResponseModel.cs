using System.Xml.Serialization;

namespace Mediator.In.Cms.InquiryIbanByCardNumber.Models
{
    public class ResponseModel
    {
        public string MainAccountNumber { get; set; }
        public string Iban { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
}