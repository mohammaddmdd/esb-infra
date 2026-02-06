using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Cms.CustomerInformationMatching
{
    //[Serializable()]
    //[System.ComponentModel.DesignerCategory("code")]
    //[XmlType(AnonymousType = true)]
    //[XmlRoot("com.fanap.cms.service.valueobjects.CardInfoVO", Namespace = "", IsNullable = false)]
    //public class CardInfoVO
    //{
    //    public string rsCode { get; set; }
    //    public string message { get; set; }
    //    public string inputData { get; set; }
    //    public string coreRSCode { get; set; }
    //    public string customerFullName { get; set; }
    //    public byte cardState { get; set; }
    //    public string mainAccountNumber { get; set; }
    //    public byte accountType { get; set; }
    //    public uint nin { get; set; }
    //    public string address { get; set; }
    //    public ulong mobile { get; set; }
    //    public byte cardType { get; set; }
    //    public string subsidiaryAccountNumbers { get; set; }
    //}

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardInfoVO")]
    public class CardInfoVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "customerFullName")]
        public string CustomerFullName { get; set; }
        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; }
        [XmlElement(ElementName = "mainAccountNumber")]
        public string MainAccountNumber { get; set; }
        [XmlElement(ElementName = "accountType")]
        public string AccountType { get; set; }
        [XmlElement(ElementName = "nin")]
        public string Nin { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "mobile")]
        public string Mobile { get; set; }
        [XmlElement(ElementName = "cardType")]
        public string CardType { get; set; }
        [XmlElement(ElementName = "subsidiaryAccountNumbers")]
        public string SubsidiaryAccountNumbers { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
    }


}
