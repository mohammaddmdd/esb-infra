using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoadDepositByOldIban.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositIbanVO")]
   public class ResponseModel
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "newIban")]
        public string NewIban { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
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