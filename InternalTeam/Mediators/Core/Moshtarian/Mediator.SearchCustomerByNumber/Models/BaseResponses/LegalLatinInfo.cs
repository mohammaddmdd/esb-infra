using System.Xml.Serialization;

namespace Mediator.SearchCustomerByNumber.Models.BaseResponses
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.LegalLatinInfoVO")]
    public class LegalLatinInfo
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
    }

    [XmlRoot(ElementName = "legalLatinInfoVO")]
    public class LegalLatinInfoVO
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.LegalLatinInfoVO")]
        public LegalLatinInfo LegalLatinInfo { get; set; }
    }
}