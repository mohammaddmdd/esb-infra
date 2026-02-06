using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddAutoReceiveInstallment.Models
{

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.file.AutomaticInstallmentVO")] // bozorgi koochiki horoof
    public class ResponseModel
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FilenNmber { get; set; }
        [XmlElement(ElementName = "depositNumbers")]
        public string DepositNumbers { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }

    }

    [XmlRoot(ElementName = "otherValues")]
    public class OtherValues
    {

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
