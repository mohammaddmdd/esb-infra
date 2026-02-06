using System.Xml.Serialization;

namespace Mediator.SearchCustomerByNumber.Models.BaseResponses
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchLegalActivityTypeVO")]
    public class SearchLegalActivityTypeVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }

        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
    }

    [XmlRoot(ElementName = "searchLegalActivityType")]
    public class SearchLegalActivityType
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchLegalActivityTypeVO")]
        public SearchLegalActivityTypeVO SearchLegalActivityTypeVO { get; set; }
    }
}