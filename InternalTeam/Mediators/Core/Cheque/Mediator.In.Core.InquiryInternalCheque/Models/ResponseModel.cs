using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.InquiryInternalCheque.Models
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.ChequeOwnerCustomerVO")]
    public class ChequeOwnerCustomerVO
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "idType")]
        public string IdType { get; set; }
        [XmlElement(ElementName = "identificationCode")]
        public string IdentificationCode { get; set; }
        [XmlElement(ElementName = "shahabCode")]
        public string ShahabCode { get; set; }
    }

    [XmlRoot(ElementName = "chequeOwnerCustomerVOList")]
    public class ChequeOwnerCustomerVOList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.ChequeOwnerCustomerVO")]
        public List<ChequeOwnerCustomerVO> ChequeOwnerCustomerVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.InquiryPichakChequeService")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "seri")]
        public string Seri { get; set; }
        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }
        [XmlElement(ElementName = "chequeOwnerCustomerVOList")]
        public ChequeOwnerCustomerVOList ChequeOwnerCustomerVOList { get; set; }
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


