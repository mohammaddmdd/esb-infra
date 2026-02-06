using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchChequeIssuance.Models.ResponseModel
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeIssuanceRequestVO")]
    public class ResponseApiChequeIssuanceRequestVO
    {
        [XmlElement(ElementName = "requestType")]
        public string RequestType { get; set; }

        [XmlElement(ElementName = "chequeNumber")]
        public string ChequeNumber { get; set; }

        [XmlElement(ElementName = "sayadSerialNumber")]
        public string SayadSerialNumber { get; set; }

        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "requestStatus")]
        public string RequestStatus { get; set; }

        [XmlElement(ElementName = "acquireBankCode")]
        public string AcquireBankCode { get; set; }

        [XmlElement(ElementName = "acquireBranchCode")]
        public string AcquireBranchCode { get; set; }

        [XmlElement(ElementName = "darVajh")]
        public string DarVajh { get; set; }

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

        [XmlElement(ElementName = "requestDate")]
        public string RequestDate { get; set; }
    }
}
