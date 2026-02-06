using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetClearedChequeByIdCheque.Models
{
    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class Error
    {
        [XmlElement(ElementName = "ErrorCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ErrorCode { get; set; }
        [XmlElement(ElementName = "Field", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string Field { get; set; }
    }    

    [XmlRoot(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class ErrorList
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public List<Error> Errors { get; set; }
    }

    [XmlRoot(ElementName = "BouncedReason", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class BouncedReason
    {
        [XmlElement(ElementName = "int", Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
        public List<int?> Int { get; set; }
    }

    [XmlRoot(ElementName = "Cheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class Cheque
    {
        [XmlElement(ElementName = "Amount", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "BankCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BankCode { get; set; }
        [XmlElement(ElementName = "BouncedAmount", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BouncedAmount { get; set; }
        [XmlElement(ElementName = "BouncedDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BouncedDate { get; set; }
        [XmlElement(ElementName = "BouncedReason", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public BouncedReason BouncedReason { get; set; }
        [XmlElement(ElementName = "BranchBounced", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BranchBounced { get; set; }
        [XmlElement(ElementName = "BranchOrigin", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BranchOrigin { get; set; }
        [XmlElement(ElementName = "ChannelKind", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ChannelKind { get; set; }
        [XmlElement(ElementName = "CurrencyCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string CurrencyCode { get; set; }
        [XmlElement(ElementName = "CurrencyRate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string CurrencyRate { get; set; }
        [XmlElement(ElementName = "DeadlineDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string DeadlineDate { get; set; }
        [XmlElement(ElementName = "IBAN", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string IBAN { get; set; }
        [XmlElement(ElementName = "Serial", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string Serial { get; set; }
        [XmlElement(ElementName = "LetterDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string LetterDate { get; set; }
        [XmlElement(ElementName = "LetterNumber", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string LetterNumber { get; set; }
        [XmlElement(ElementName = "BouncedBranchName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BouncedBranchName { get; set; }
        [XmlElement(ElementName = "IdCheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string IdCheque { get; set; }
        [XmlElement(ElementName = "OriginBranchName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string OriginBranchName { get; set; }
        [XmlElement(ElementName = "ClearedBank", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ClearedBank { get; set; }
        [XmlElement(ElementName = "ClearedBranch", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ClearedBranch { get; set; }
        [XmlElement(ElementName = "ClearedBranchName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ClearedBranchName { get; set; }
        [XmlElement(ElementName = "ClearedDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ClearedDate { get; set; }
        [XmlElement(ElementName = "ClearedType", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ClearedType { get; set; }
    }

    [XmlRoot(ElementName = "CustomerModel", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class CustomerModel
    {
        [XmlElement(ElementName = "FirstName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "LastName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "NationalId", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "PersonType", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string PersonType { get; set; }
        [XmlElement(ElementName = "CustomerType", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string CustomerType { get; set; }
    }

    [XmlRoot(ElementName = "Customers", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class Customers
    {
        [XmlElement(ElementName = "CustomerModel", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public List<CustomerModel> CustomerModel { get; set; }
    }

    [XmlRoot(ElementName = "GetClearedChequeByIdChequeResult", Namespace = "http://tempuri.org/")]
    public class GetClearedChequeByIdChequeResult
    {
        [XmlElement(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public ErrorList ErrorList { get; set; }
        [XmlElement(ElementName = "IsValid", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string IsValid { get; set; }
        [XmlElement(ElementName = "RequestDateTime", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public DateTime? RequestDateTime { get; set; }
        [XmlElement(ElementName = "RequestInfo", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string RequestInfo { get; set; }
        [XmlElement(ElementName = "Cheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public Cheque Cheque { get; set; }
        [XmlElement(ElementName = "Customers", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public Customers Customers { get; set; }
    }

    [XmlRoot(ElementName = "GetClearedChequeByIdChequeResponse", Namespace = "http://tempuri.org/")]
    public class GetClearedChequeByIdChequeResponse
    {
        [XmlElement(ElementName = "GetClearedChequeByIdChequeResult", Namespace = "http://tempuri.org/")]
        public GetClearedChequeByIdChequeResult GetClearedChequeByIdChequeResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetClearedChequeByIdChequeResponse", Namespace = "http://tempuri.org/")]
        public GetClearedChequeByIdChequeResponse GetClearedChequeByIdChequeResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}