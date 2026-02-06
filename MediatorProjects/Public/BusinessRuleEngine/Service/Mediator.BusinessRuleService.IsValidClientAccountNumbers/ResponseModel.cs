using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.BusinessRuleService.IsValidClientAccountNumbers
{
   public class ResponseModel
    {
        [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositInfoLightVO")]
        public class DepositInfoLightVO
        {
            [XmlElement(ElementName = "depositNumber")]
            public string DepositNumber { get; set; }
            [XmlElement(ElementName = "mainCustomerNumber")]
            public string MainCustomerNumber { get; set; }
            [XmlElement(ElementName = "depositTitle")]
            public string DepositTitle { get; set; }
            [XmlElement(ElementName = "depositTypeNumber")]
            public string DepositTypeNumber { get; set; }
            [XmlElement(ElementName = "depositTypeTitle")]
            public string DepositTypeTitle { get; set; }
            [XmlElement(ElementName = "customerRelationWithDepositPersian")]
            public string CustomerRelationWithDepositPersian { get; set; }
            [XmlElement(ElementName = "customerRelationWithDepositEnglish")]
            public string CustomerRelationWithDepositEnglish { get; set; }
            [XmlElement(ElementName = "depositState")]
            public string DepositState { get; set; }
            [XmlElement(ElementName = "currencyName")]
            public string CurrencyName { get; set; }
            [XmlElement(ElementName = "currencySwiftCode")]
            public string CurrencySwiftCode { get; set; }
            [XmlElement(ElementName = "withdrawRight")]
            public string WithdrawRight { get; set; }
            [XmlElement(ElementName = "branchCode")]
            public string BranchCode { get; set; }
            [XmlElement(ElementName = "depositIban")]
            public string DepositIban { get; set; }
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
}
