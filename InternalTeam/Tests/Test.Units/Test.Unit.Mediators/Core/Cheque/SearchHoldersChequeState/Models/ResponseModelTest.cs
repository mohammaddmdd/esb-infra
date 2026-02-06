using System.Xml.Serialization;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Models
{
    [XmlRoot(ElementName = "com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO")]
    public class ApiChequeDepositSearchResultVO
    {
        [XmlElement(ElementName = "bankCode")]
        public string BankCode { get; set; }

        [XmlElement(ElementName = "bankName")]
        public string BankName { get; set; }

        [XmlElement(ElementName = "chequeNumber")]
        public string ChequeNumber { get; set; }

        [XmlElement(ElementName = "chequeDate")]
        public string ChequeDate { get; set; }

        [XmlElement(ElementName = "chequeAmount")]
        public string ChequeAmount { get; set; }

        [XmlElement(ElementName = "chequeState")]
        public string ChequeState { get; set; }

        [XmlElement(ElementName = "lastRequestState")]
        public string LastRequestState { get; set; }

        [XmlElement(ElementName = "lastRequestStateDate")]
        public string LastRequestStateDate { get; set; }

        [XmlElement(ElementName = "totalCount")]
        public string TotalCount { get; set; }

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

        [XmlElement(ElementName = "responseMessage")]
        public string ResponseMessage { get; set; }

        [XmlElement(ElementName = "responseCode")]
        public string ResponseCode { get; set; }

        [XmlElement(ElementName = "isChequeStateDeleted")]
        public bool IsChequeStateDeleted { get; set; }

        [XmlElement(ElementName = "deletechequedepositreason")]
        public string Deletechequedepositreason { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "com.fanap.business.cheque.chakavak4.valueobject.chequeDeposit.ApiChequeDepositSearchResultVO")]
        public List<ApiChequeDepositSearchResultVO> ApiChequeDepositSearchResultVO { get; set; }
    }
}
