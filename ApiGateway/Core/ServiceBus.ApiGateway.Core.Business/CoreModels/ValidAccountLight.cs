using System.Collections.Generic;
using System.Xml.Serialization;

namespace ServiceBus.ApiGateway.Core.Business.CoreModels
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO")]
    public class DepositInfoLightVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "depositIban")]
        public string DepositIban { get; set; }
        [XmlElement(ElementName = "mainCustomerNumber")]
        public string MainCustomerNumber { get; set; }
        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }
        [XmlElement(ElementName = "depositTypeNumber")]
        public string DepositTypeNumber { get; set; }
        [XmlElement(ElementName = "depositState")]
        public string DepositState { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "depositInfoVOs")]
    public class DepositInfoVOs
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO")]
        public List<DepositInfoLightVO> DepositInfoLightVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO")]
    public class CustomerDepositsInfoVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "depositInfoVOs")]
        public DepositInfoVOs DepositInfoVOs { get; set; }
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

