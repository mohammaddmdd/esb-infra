using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace ServiceBus.ApiGateway.BTM.ResponseModels
{
    [XmlRoot(ElementName = "list")]
    public class InstallmentOfflineReverseResponse
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public List<SearchLoanFileVO> SearchLoanFiles { get; set; }

        [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public class SearchLoanFileVO
        {
            [XmlElement(ElementName = "number")]
            public string Number { get; set; }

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

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositsInfoVO")]
    public class CustomerDepositsInfoVO : GeneralVO
    {
    }
}
