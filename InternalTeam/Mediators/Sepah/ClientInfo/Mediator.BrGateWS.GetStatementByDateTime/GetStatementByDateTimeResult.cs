using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.BrGateWS.GetStatementByDateTime
{
    [XmlRoot(ElementName = "WorkContext", Namespace = "http://oracle.com/weblogic/soap/workarea/")]
    public class WorkContext
    {
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Header
    {
        [XmlElement(ElementName = "WorkContext", Namespace = "http://oracle.com/weblogic/soap/workarea/")]
        public WorkContext WorkContext { get; set; }
    }

    [XmlRoot(ElementName = "return")]
    public class Return
    {
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "balanceAmount")]
        public string BalanceAmount { get; set; }
        [XmlElement(ElementName = "bed")]
        public string Bed { get; set; }
        [XmlElement(ElementName = "bes")]
        public string Bes { get; set; }
        [XmlElement(ElementName = "transactionDate")]
        public string TransactionDate { get; set; }
        [XmlElement(ElementName = "transactionTime")]
        public string TransactionTime { get; set; }
        [XmlElement(ElementName = "transactionDescriptionCode")]
        public string TransactionDescriptionCode { get; set; }
        [XmlElement(ElementName = "acquirerImd")]
        public string AcquirerImd { get; set; }
        [XmlElement(ElementName = "acquireCode")]
        public string AcquireCode { get; set; }
        [XmlElement(ElementName = "acquireName")]
        public string AcquireName { get; set; }
        [XmlElement(ElementName = "docNumber")]
        public string DocNumber { get; set; }
        [XmlElement(ElementName = "sideAccountNumber")]
        public string SideAccountNumber { get; set; }
        [XmlElement(ElementName = "sideName")]
        public string SideName { get; set; }
        [XmlElement(ElementName = "sideNationalCode")]
        public string SideNationalCode { get; set; }
        [XmlElement(ElementName = "gateType")]
        public string GateType { get; set; }
        [XmlElement(ElementName = "gateSequence")]
        public string GateSequence { get; set; }
        [XmlElement(ElementName = "specialNumber")]
        public string SpecialNumber { get; set; }
        [XmlElement(ElementName = "optionalDescription")]
        public string OptionalDescription { get; set; }
        [XmlElement(ElementName = "coreDate")]
        public string CoreDate { get; set; }
        [XmlElement(ElementName = "coreTime")]
        public string CoreTime { get; set; }
        [XmlElement(ElementName = "sideImd")]
        public string SideImd { get; set; }
        [XmlElement(ElementName = "cardNumber")]
        public string CardNumber { get; set; }
        [XmlElement(ElementName = "sideCardNumber")]
        public string SideCardNumber { get; set; }
        [XmlElement(ElementName = "pursuitNumber")]
        public string PursuitNumber { get; set; }
        [XmlElement(ElementName = "rrn")]
        public string Rrn { get; set; }
        [XmlElement(ElementName = "operatorCode")]
        public string OperatorCode { get; set; }
        [XmlElement(ElementName = "terminalNumber")]
        public string TerminalNumber { get; set; }

        //[XmlElement(ElementName = "id")]
        //public string Id { get; set; }
    }

    [XmlRoot(ElementName = "getStatementByDateTimeResponse", Namespace = "http://ws/")]
    public class GetStatementByDateTimeResponse
    {
        [XmlElement(ElementName = "return")]
        public Return Return { get; set; }
        [XmlAttribute(AttributeName = "ns0", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns0 { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "getStatementByDateTimeResponse", Namespace = "http://ws/")]
        public GetStatementByDateTimeResponse GetStatementByDateTimeResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Header Header { get; set; }
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "S", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string S { get; set; }
    }


}