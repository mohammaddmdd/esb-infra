using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Cms.InsertCreditTransactionRequest
{
    public interface IResponseModel
    {
        string RsCode { get; set; }
        string Message { get; set; }
        string InputData { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.transactionrequest.CreditTransactionRequestResponseVO")]
    public class ResponseModel : IResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "transactionSequenceCounter")]
        public string TransactionSequenceCounter { get; set; }
        [XmlElement(ElementName = "openToBuy")]
        public string OpenToBuy { get; set; }
        [XmlElement(ElementName = "transactionRSCode")]
        public string TransactionRSCode { get; set; }
        [XmlElement(ElementName = "cardAccountState")]
        public string CardAccountState { get; set; }
        [XmlElement(ElementName = "creditTransactionVOList")]
        public CreditTransactionVOList CreditTransactionVOList { get; set; }

    }

    [XmlRoot(ElementName = "creditTransactionVOList")]
    public class CreditTransactionVOList
    {
        [XmlElement(ElementName = "com.fanap.ccms.valueobjects.billing.CreditTransactionVO")]
        public List<CreditTransactionVO> CreditTransactionVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.billing.CreditTransactionVO")]
    public class CreditTransactionVO
    {
        [XmlElement(ElementName = "index")]
        public string Index { get; set; }
        [XmlElement(ElementName = "TransactionDate")]
        public string TransactionDate { get; set; }
        [XmlElement(ElementName = "TransactionTime")]
        public string TransactionTime { get; set; }
        [XmlElement(ElementName = "TrxRequestIfxType")]
        public string TrxRequestIfxType { get; set; }
        [XmlElement(ElementName = "SettleType")]
        public string SettleType { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "openToBuy")]
        public string OpenToBuy { get; set; }
        [XmlElement(ElementName = "transactionSequenceCounter")]
        public string TransactionSequenceCounter { get; set; }
    }
}
