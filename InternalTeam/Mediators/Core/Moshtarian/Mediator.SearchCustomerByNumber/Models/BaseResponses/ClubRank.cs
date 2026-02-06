using System.Xml.Serialization;

namespace Mediator.SearchCustomerByNumber.Models.BaseResponses
{
    [XmlRoot(ElementName = "clubRankVO")]
    public class ClubRank
    {
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }
}
