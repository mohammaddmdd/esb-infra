using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models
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

    [XmlRoot(ElementName = "ClearedChequeCustomerModel", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class ClearedChequeCustomerModel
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
        [XmlElement(ElementName = "BouncedBranchName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string BouncedBranchName { get; set; }
        [XmlElement(ElementName = "CustomerType", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string CustomerType { get; set; }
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

    [XmlRoot(ElementName = "Cheques", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class Cheques
    {
        [XmlElement(ElementName = "ClearedChequeCustomerModel", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public List<ClearedChequeCustomerModel> ClearedChequeCustomerModel { get; set; }
    }

    [XmlRoot(ElementName = "Person", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class Person
    {
        [XmlElement(ElementName = "FirstName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "LastName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "NationalId", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "PersonType", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string PersonType { get; set; }
    }

    [XmlRoot(ElementName = "GetClearedChequesByPersonInfoResult", Namespace = "http://tempuri.org/")]
    public class GetClearedChequesByPersonInfoResult
    {
        [XmlElement(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public ErrorList ErrorList { get; set; }
        [XmlElement(ElementName = "IsValid", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string IsValid { get; set; }
        [XmlElement(ElementName = "RequestDateTime", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public DateTime? RequestDateTime { get; set; }
        [XmlElement(ElementName = "RequestInfo", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string RequestInfo { get; set; }
        [XmlElement(ElementName = "Cheques", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public Cheques Cheques { get; set; }
        [XmlElement(ElementName = "Person", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public Person Person { get; set; }
    }

    [XmlRoot(ElementName = "GetClearedChequesByPersonInfoResponse", Namespace = "http://tempuri.org/")]
    public class GetClearedChequesByPersonInfoResponse
    {
        [XmlElement(ElementName = "GetClearedChequesByPersonInfoResult", Namespace = "http://tempuri.org/")]
        public GetClearedChequesByPersonInfoResult GetClearedChequesByPersonInfoResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetClearedChequesByPersonInfoResponse", Namespace = "http://tempuri.org/")]
        public GetClearedChequesByPersonInfoResponse GetClearedChequesByPersonInfoResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
