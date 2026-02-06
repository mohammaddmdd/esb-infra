using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchSatnaAllState.Models
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.SatnaAllStateSearchInfoVO")]
    public class SatnaAllStateSearchInfoVO
    {
        [XmlElement(ElementName = "c2cPersianState")]
        public string C2cPersianState { get; set; }
        [XmlElement(ElementName = "c2cForeignState")]
        public string C2cForeignState { get; set; }
        [XmlElement(ElementName = "b2cPersianState")]
        public string B2cPersianState { get; set; }
        [XmlElement(ElementName = "b2cForeignState")]
        public string B2cForeignState { get; set; }
        [XmlElement(ElementName = "b2bPersianState")]
        public string B2bPersianState { get; set; }
        [XmlElement(ElementName = "b2bForeignState")]
        public string B2bForeignState { get; set; }
    }

    [XmlRoot(ElementName = "satnaAllStateSearchInfoVOs")]
    public class SatnaAllStateSearchInfoVOs
    {
        [XmlElement(ElementName = "com.fanap.business.satna.valueobjects.SatnaAllStateSearchInfoVO")]
        public List<SatnaAllStateSearchInfoVO> SatnaAllStateSearchInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.SatnaAllStateSearchReturnVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "satnaAllStateSearchInfoVOs")]
        public SatnaAllStateSearchInfoVOs SatnaAllStateSearchInfoVOs { get; set; }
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
