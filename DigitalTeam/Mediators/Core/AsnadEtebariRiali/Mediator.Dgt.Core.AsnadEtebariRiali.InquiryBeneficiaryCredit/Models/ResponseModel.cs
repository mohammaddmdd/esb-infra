using Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models.ResponseModels;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryBeneficiaryCredit.Models
{
    [XmlRoot(ElementName = "list")]
    public class Response
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcActiveCustomerCreditVO")]
        public ResponseActiveCustomerCredit IlcActiveCustomerCreditVO { get; set; }
    }
}