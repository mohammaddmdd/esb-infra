
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Cms.GetClosedCardAccounts.Models
{

    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO")]
    public class ClosedCardAccountVO
    {

        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "cardPAN")]
        public string CardNumber { get; set; }

        [XmlElement(ElementName = "changeStateDate")]
        public string ChangeStateDate { get; set; }

        [XmlElement(ElementName = "creationDate")]
        public string CreationDate { get; set; }

        [XmlElement(ElementName = "cardAccountGroupCode")]
        public string CardAccountGroupCode { get; set; }

        private string creditLimit;
        [XmlElement(ElementName = "creditLimit")]
        public string CreditLimit {
            get { return creditLimit; }
            set { creditLimit = Decimal.Parse(value, System.Globalization.NumberStyles.Any).ToString(); }
        }

    }

    [XmlRoot(ElementName = "cardAccountsList")]
    public class CardAccountsList
    {
        [XmlElement(ElementName = "com.fanap.ccms.valueobjects.service.response.cardaccount.ClosedCardAccountVO")]
        public List<ClosedCardAccountVO> ClosedCardAccountVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.cardaccount.GetClosedCardAccountsResponseVO")]
    public class GetClosedCardAccountsResponseVO
    {

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }

        [XmlElement(ElementName = "cardAccountsList")]
        public CardAccountsList CardAccountsList { get; set; }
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
