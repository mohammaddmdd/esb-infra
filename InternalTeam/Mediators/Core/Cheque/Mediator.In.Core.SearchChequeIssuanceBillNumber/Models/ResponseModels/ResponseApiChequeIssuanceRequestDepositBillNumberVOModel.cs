using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchChequeIssuanceBillNumber.Models.ResponseModels
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeIssuanceRequestDepositBillNumberVO")]
    public class ResponseApiChequeIssuanceRequestDepositBillNumberVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }

        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }

        [XmlElement(ElementName = "certified")]
        public string Certified { get; set; }

        [XmlElement(ElementName = "chequeNumber")]
        public string ChequeNumber { get; set; }

        [XmlElement(ElementName = "issuerBankCode")]
        public string IssuerBankCode { get; set; }

        [XmlElement(ElementName = "depositBillNumber")]
        public string DepositBillNumber { get; set; }

        [XmlElement(ElementName = "currentBranch")]
        public string CurrentBranch { get; set; }
    }
}