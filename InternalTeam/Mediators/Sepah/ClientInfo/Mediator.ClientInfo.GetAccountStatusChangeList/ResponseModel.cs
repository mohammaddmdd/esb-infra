using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ClientInfo.GetAccountStatusChangeList
{
    [XmlRoot(ElementName = "reasonBlockAccount")]
    public class ReasonBlockAccount
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "accountStatusRecordType")]
    public class AccountStatusRecordType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "accountStatusActionType")]
    public class AccountStatusActionType
    {
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountStatusChangeVO")]
    public class AccountStatusChangeVO
    {
        [XmlElement(ElementName = "transactionDate")]
        public string TransactionDate { get; set; }
        [XmlElement(ElementName = "transactionTime")]
        public string TransactionTime { get; set; }
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "reasonBlockAccount")]
        public ReasonBlockAccount ReasonBlockAccount { get; set; }
        [XmlElement(ElementName = "accountStatusRecordType")]
        public AccountStatusRecordType AccountStatusRecordType { get; set; }
        [XmlElement(ElementName = "letterDate")]
        public string LetterDate { get; set; }
        [XmlElement(ElementName = "letterNumber")]
        public string LetterNumber { get; set; }
        [XmlElement(ElementName = "applicant")]
        public string Applicant { get; set; }
        [XmlElement(ElementName = "blockingAmount")]
        public string BlockingAmount { get; set; }
        [XmlElement(ElementName = "accountStatusActionType")]
        public AccountStatusActionType AccountStatusActionType { get; set; }
        [XmlElement(ElementName = "traceNumber")]
        public string TraceNumber { get; set; }

    }

    [XmlRoot(ElementName = "accountStatusChangeList")]
    public class AccountStatusChangeList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.AccountStatusChangeVO")]
        public List<AccountStatusChangeVO> AccountStatusChangeVOList { get; set; }
        public ClientInfo clientInfo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.GetAccountStatusChangeListVO")]
    public class ResponseModel: GeneralVO
    {
        [XmlElement(ElementName = "accountStatusChangeList")]
        public AccountStatusChangeList AccountStatusChangeList { get; set; }       
    }
}
