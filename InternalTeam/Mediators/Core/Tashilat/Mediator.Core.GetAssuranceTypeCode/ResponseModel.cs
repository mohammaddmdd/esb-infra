using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.Core.GetAssuranceTypeCode
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo")]
    public class SearchAssuranceTypeVo
    {
        [XmlElement(ElementName = "assuranceTypeName")]
        public string AssuranceTypeName { get; set; }

        [XmlElement(ElementName = "assuranceTypeCode")]
        public string AssuranceTypeCode { get; set; }
    }

    [XmlRoot(ElementName = "searchAssuranceTypeVoList")]
    public class SearchAssuranceTypeVoList
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeVo")]
        public List<SearchAssuranceTypeVo> SearchAssuranceTypeVo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.assurance.SearchAssuranceTypeReturnVO")]
    public class SearchAssuranceTypeReturnVO
    {
        [XmlElement(ElementName = "searchAssuranceTypeVoList")]
        public SearchAssuranceTypeVoList SearchAssuranceTypeVoList { get; set; }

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
