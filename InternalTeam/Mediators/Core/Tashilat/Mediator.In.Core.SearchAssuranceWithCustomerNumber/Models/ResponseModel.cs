using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchAssuranceWithCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.dto.shared.AssuranceDTO")]
    public class AssuranceDTO
    {
        [XmlElement(ElementName = "assuranceSerial")]
        public string AssuranceSerial { get; set; }

        [XmlElement(ElementName = "assuranceName")]
        public string AssuranceName { get; set; }

        [XmlElement(ElementName = "assurancePrice")]
        public string AssurancePrice { get; set; }

        [XmlElement(ElementName = "usedAssurancePrice")]
        public string UsedAssurancePrice { get; set; }

        [XmlElement(ElementName = "subSystem")]
        public string SubSystem { get; set; }

        [XmlElement(ElementName = "identifier")]
        public string Identifier { get; set; }

        [XmlElement(ElementName = "usedPerIdentifier")]
        public string UsedPerIdentifier { get; set; }
    }

    [XmlRoot(ElementName = "assuranceDTOList")]
    public class AssuranceDTOList
    {
        [XmlElement(ElementName = "com.fanap.business.cmplexpenditure.dto.shared.AssuranceDTO")]
        public List<AssuranceDTO> AssuranceDTO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.dto.shared.SearchAssuranceDTO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "assuranceDTOList")]
        public AssuranceDTOList AssuranceDTOList { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }

        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}
