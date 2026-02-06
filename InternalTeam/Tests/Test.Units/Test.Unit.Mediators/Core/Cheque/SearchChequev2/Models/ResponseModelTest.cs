using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Cheque.SearchChequev2.Models
{

    [XmlRoot(ElementName = "com.fanap.business.cheque.dashboard.api.dto.SharedChequeDtoList")]
    public  class ResponseModelTest
    {
        [XmlElement(ElementName = "cheques")]
        public Cheques Cheques { get; set; }
        [XmlElement(ElementName = "count")]
        public string Count { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }

    }
    [XmlRoot(ElementName = "cheques")]
    public class Cheques
    {
        [XmlElement(ElementName = "com.fanap.business.cheque.dashboard.api.dto.SharedChequeDto")]
        public List<SharedChequeDto> SharedChequeList { get; set; }
    }

    
    public  class SharedChequeDto
    {
        [XmlElement(ElementName = "chequeNumber")]
        public string ChequeNumber { get; set; }
        [XmlElement(ElementName = "committedDepositNumber")]
        public string CommittedDepositNumber { get; set; }
        [XmlElement(ElementName = "sayadSerialNumber")]
        public string SayadSerialNumber { get; set; }
        
        [XmlElement(ElementName = "acquireDepositNumber")]
        public string AcquireDepositNumber { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "ownerBank")]
        public OwnerBank OwnerBank { get; set; }
        [XmlElement(ElementName = "ownerBranch")]
        public OwnerBranch OwnerBranch { get; set; }
        [XmlElement(ElementName = "currency")]
        public Currency Currency { get; set; }
        [XmlElement(ElementName = "chequeState")]
        public ChequeState ChequeState { get; set; }
        [XmlElement(ElementName = "chequeType")]
        public ChequeType ChequeType { get; set; }
        [XmlElement(ElementName = "chequeMediaType")]
        public ChequeMediaType ChequeMediaType { get; set; }
        [XmlElement(ElementName = "isChequeBlocked")]
        public string IsChequeBlocked { get; set; }
        [XmlElement(ElementName = "isResolveNegativeEffect")]
        public string IsResolveNegativeEffect { get; set; }
    }


    [XmlRoot(ElementName = "ownerBank")]
    public class OwnerBank
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "ownerBranch")]
    public class OwnerBranch
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "samCode")]
        public string SamCode { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

    }

    [XmlRoot(ElementName = "currency")]
    public class Currency
    {
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

    }

    [XmlRoot(ElementName = "chequeState")]
    public class ChequeState
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }

    }


    [XmlRoot(ElementName = "chequeType")]
    public class ChequeType
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }

    }

    [XmlRoot(ElementName = "chequeMediaType")]
    public class ChequeMediaType
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
    }

    
    public class OtherValues
    {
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