using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ClientInfo.GetAccountAvgByDate
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountAverageByDateVO")]
    public class AccountAverageByDateVO
    {
        [XmlElement(ElementName = "count")]
        public string Count { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
    }

    [XmlRoot(ElementName = "accountAverageByDateList")]
    public class AccountAverageByDateList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountAverageByDateVO")]
        public List<AccountAverageByDateVO> AccountAverageByDateVOList { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountAverageListVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "average")]
        public string Average { get; set; }
        [XmlElement(ElementName = "accountAverageByDateList")]
        public AccountAverageByDateList AccountAverageByDateList { get; set; }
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
