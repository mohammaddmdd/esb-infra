using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;


namespace Mediator.Core.GetDebtCollectionTypes
{
    [XmlRoot(ElementName = "com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO")]
    public class DCTypeServiceDTO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
    }

    [XmlRoot(ElementName = "dcTypeServiceDTOList")]
    public class DcTypeServiceDTOList
    {
        [XmlElement(ElementName = "com.fanap.service.debtcollection.serviceobjects.DCTypeServiceDTO")]
        public List<DCTypeServiceDTO> DCTypeServiceDTO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.debtcollection.serviceobjects.DCTypeDataListDTO")]
    public class DCTypeDataListDTO
    {
        [XmlElement(ElementName = "dcTypeServiceDTOList")]
        public DcTypeServiceDTOList DcTypeServiceDTOList { get; set; }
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
