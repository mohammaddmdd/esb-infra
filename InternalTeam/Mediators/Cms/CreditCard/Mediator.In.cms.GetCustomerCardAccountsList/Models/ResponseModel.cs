using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Cms.GetCustomerCardAccountsList.Models
{
    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO")]
    public class CardAccountBriefInfoVO {
    [XmlElement(ElementName = "fileNumber")]
    public string FileNumber { get; set; }
    [XmlElement(ElementName = "cardAccountState")]
    public string CardAccountState { get; set; }
    [XmlElement(ElementName = "macnaCode")]
    public string MacnaCode { get; set; }
    [XmlElement(ElementName = "creationDate")]
    public string CreationDate { get; set; }
    [XmlElement(ElementName = "expireDate")]
    public string ExpireDate { get; set; }
    [XmlElement(ElementName = "mainCardPAN")]
    public string MainCardPAN { get; set; }
    [XmlElement(ElementName = "creditLimit")]
    public string CreditLimit { get; set; }
}

[XmlRoot(ElementName = "cardAccountVOS")]
public class CardAccountVOS
{
    [XmlElement(ElementName = "com.fanap.ccms.valueobjects.cardaccount.CardAccountBriefInfoVO")]
    public List<CardAccountBriefInfoVO> CardAccountBriefInfoVO { get; set; }
}

[XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.cardaccount.CustomerCardAccountsResponseVO")]
public class CustomerCardAccountsResponseVO {
[XmlElement(ElementName = "rsCode")]
public string RsCode { get; set; }
[XmlElement(ElementName = "inputData")]
public string InputData { get; set; }
[XmlElement(ElementName = "message")]
public string Message { get; set; }
[XmlElement(ElementName = "coreRSCode")]
public string CoreRSCode { get; set; }
[XmlElement(ElementName = "cardAccountVOS")]
public CardAccountVOS CardAccountVOS { get; set; }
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
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }
}
