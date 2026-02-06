using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchPayaAllState.Models
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHAllStateSearchInfoVO")]
    public class ACHAllStateSearchInfoVO
    {
        [XmlElement(ElementName = "ctPersianState")]
        public string CtPersianState { get; set; }
        [XmlElement(ElementName = "ctForeignState")]
        public string CtForeignState { get; set; }
        [XmlElement(ElementName = "frPersianState")]
        public string FrPersianState { get; set; }
        [XmlElement(ElementName = "frForeignState")]
        public string FrForeignState { get; set; }
        [XmlElement(ElementName = "ictPersianState")]
        public string IctPersianState { get; set; }
        [XmlElement(ElementName = "ictForeignState")]
        public string IctForeignState { get; set; }
        [XmlElement(ElementName = "rctPersianState")]
        public string RctPersianState { get; set; }
        [XmlElement(ElementName = "rctForeignState")]
        public string RctForeignState { get; set; }
    }

    [XmlRoot(ElementName = "achAllStateSearchInfoVOs")]
    public class AchAllStateSearchInfoVOs
    {
        [XmlElement(ElementName = "com.fanap.business.ach.valueobjects.ACHAllStateSearchInfoVO")]
        public List<ACHAllStateSearchInfoVO> ACHAllStateSearchInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHAllStateSearchReturnVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "achAllStateSearchInfoVOs")]
        public AchAllStateSearchInfoVOs AchAllStateSearchInfoVOs { get; set; }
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
