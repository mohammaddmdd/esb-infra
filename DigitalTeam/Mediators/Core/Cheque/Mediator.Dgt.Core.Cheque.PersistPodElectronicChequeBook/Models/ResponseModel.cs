using Mediator.Dgt.Core.Cheque.PersistPodElectronicChequeBook.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.Cheque.PersistPodElectronicChequeBook.Models
{
    [XmlRoot(ElementName = "com.fanap.business.cheque.chakad.dto.ElectronicChequeBookIssueResponseVO")]
    public class Response
    {
        [XmlElement(ElementName = "coreRequestId")]
        public string CoreRequestId { get; set; }

        [XmlElement(ElementName = "bankCode")]
        public string BankCode { get; set; }

        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }

        [XmlElement(ElementName = "iban")]
        public string Iban { get; set; }

        [XmlElement(ElementName = "pageCount")]
        public int PageCount { get; set; }

        [XmlElement(ElementName = "accountOwners")]
        public ResponseAccountOwner AccountOwners { get; set; }

        [XmlElement(ElementName = "signers")]
        public ResponseSigner Signers { get; set; }

        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }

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

        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}