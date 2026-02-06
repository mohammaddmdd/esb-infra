using System.Xml.Serialization;

namespace Mediator.SearchCustomerByNumber.Models.BaseResponses
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.RealLatinInfoVO")]
    public class RealLatinInfo
    {
        [XmlElement(ElementName = "fatherName")]
        public string FatherName { get; set; }

        [XmlElement(ElementName = "address")]
        public string Address { get; set; }

        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }

        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }

        [XmlElement(ElementName = "passportNumber")]
        public string PassportNumber { get; set; }

        [XmlElement(ElementName = "motherName")]
        public string MotherName { get; set; }

        [XmlElement(ElementName = "grandFatherName")]
        public string GrandFatherName { get; set; }
    }

    [XmlRoot(ElementName = "realLatinInfoVO")]
    public class RealLatinInfoVO
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.RealLatinInfoVO")]
        public RealLatinInfo RealLatinInfo { get; set; }
    }
}