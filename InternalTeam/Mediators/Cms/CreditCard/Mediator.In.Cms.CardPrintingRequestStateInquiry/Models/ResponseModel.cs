using System.Xml.Serialization;

namespace Mediator.In.Cms.CardPrintingRequestStateInquiry.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.response.CardPrintingRequestStateInquiryVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }

        [XmlElement(ElementName = "physicalCardState")]
        public string PhysicalCardState { get; set; }

        [XmlElement(ElementName = "physicalCardStateCode")]
        public string PhysicalCardStateCode { get; set; }

        [XmlElement(ElementName = "cardPrintingRequestState")]
        public string CardPrintingRequestState { get; set; }

        [XmlElement(ElementName = "cardPrintingRequestStateCode")]
        public string CardPrintingRequestStateCode { get; set; }

        [XmlElement(ElementName = "cardPrintingRequestPersonnelUId")]
        public string CardPrintingRequestPersonnelUId { get; set; }

        [XmlElement(ElementName = "cardPrintingRequestBranchCode")]
        public string CardPrintingRequestBranchCode { get; set; }

        [XmlElement(ElementName = "cardPrintingRequestBranchName")]
        public string CardPrintingRequestBranchName { get; set; }
    }
}
