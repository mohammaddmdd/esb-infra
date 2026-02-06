using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.MatchingNationalCodeAndMobileNumber
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositRelationVO")]
    public class DepositRelationVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }
        [XmlElement(ElementName = "relationType")]
        public string RelationType { get; set; }
    }

    [XmlRoot(ElementName = "relationList")]
    public class RelationList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.DepositRelationVO")]
        public List<DepositRelationVO> DepositRelationVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositRelationsVO")]
    public class DepositRelationsVO
    {
        [XmlElement(ElementName = "relationList")]
        public RelationList RelationList { get; set; }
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
