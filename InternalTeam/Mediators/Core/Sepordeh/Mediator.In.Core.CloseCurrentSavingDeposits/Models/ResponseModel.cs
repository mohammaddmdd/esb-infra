using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.CloseCurrentSavingDeposits.Models
{

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CloseCurrentSavingDepositsVO")]
        public List<CloseCurrentSavingDepositsVO> CloseCurrentSavingDepositsVOList { get; set; }
    }

    [XmlRoot(ElementName= "com.fanap.business.deposit.service.valueobjects.CloseCurrentSavingDepositsVO")]
    public class CloseCurrentSavingDepositsVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber{ get; set; }

        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }

        [XmlElement(ElementName = "depositCloseStatus")]
        public string DepositCloseStatus { get; set; }

        [XmlElement(ElementName = "depositCloseStatusMessage")]
        public string DepositCloseStatusMessage { get; set; }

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