using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ClientInfo.InstallmentContract
{
    #region firstTime
    //[XmlRoot(ElementName = "return")]
    //public class Return
    //{
    //    [XmlElement(ElementName = "amountOfInstallment")]
    //    public string AmountOfInstallment { get; set; }
    //    [XmlElement(ElementName = "gateType")]
    //    public string GateType { get; set; }
    //    [XmlElement(ElementName = "installmentPaymentDate")]
    //    public string InstallmentPaymentDate { get; set; }
    //    [XmlElement(ElementName = "installmentPaymentStatus")]
    //    public string InstallmentPaymentStatus { get; set; }
    //    [XmlElement(ElementName = "maturityDate")]
    //    public string MaturityDate { get; set; }
    //}

    //[XmlRoot(ElementName = "getStatemantInstallmentsContractResponse", Namespace = "http://ws/")]
    //public class GetStatemantInstallmentsContractResponse
    //{
    //    [XmlElement(ElementName = "return")]
    //    public List<Return> Return { get; set; }
    //    [XmlAttribute(AttributeName = "ns0", Namespace = "http://www.w3.org/2000/xmlns/")]
    //    public string Ns0 { get; set; }
    //}

    //[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //public class Body
    //{
    //    [XmlElement(ElementName = "getStatemantInstallmentsContractResponse", Namespace = "http://ws/")]
    //    public GetStatemantInstallmentsContractResponse GetStatemantInstallmentsContractResponse { get; set; }
    //}

    //[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //public class Envelope
    //{
    //    [XmlElement(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //    public string Header { get; set; }
    //    [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    //    public Body Body { get; set; }
    //    [XmlAttribute(AttributeName = "S", Namespace = "http://www.w3.org/2000/xmlns/")]
    //    public string S { get; set; }
    //}
    #endregion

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
        [XmlElement(ElementName = "amountOfInstallment")]
        public string AmountOfInstallment { get; set; }
        [XmlElement(ElementName = "gateType")]
        public string GateType { get; set; }
        [XmlElement(ElementName = "installmentPaymentDate")]
        public string InstallmentPaymentDate { get; set; }
        [XmlElement(ElementName = "installmentPaymentStatus")]
        public string InstallmentPaymentStatus { get; set; }
        [XmlElement(ElementName = "maturityDate")]
        public string MaturityDate { get; set; }
    }

    [XmlRoot(ElementName = "getStatemantInstallmentsContractResponse", Namespace = "http://ws/")]
    public class GetStatemantInstallmentsContractResponse
    {
        [XmlElement(ElementName = "return")]
        public List<Return> Return { get; set; }
        [XmlAttribute(AttributeName = "ns0", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns0 { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "getStatemantInstallmentsContractResponse", Namespace = "http://ws/")]
        public GetStatemantInstallmentsContractResponse GetStatemantInstallmentsContractResponse { get; set; }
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

    public class EsbResult
    {
        public List<StatementLoan> StatementLoan { get; set; }
    }

    public class StatementLoan
    {
        public string MaturityDate { get; set; }
        public string InstallmentPaymentDate { get; set; }
        public string GateType { get; set; }
        public string GateIndex { get; set; }
        public string AmountOfInstallment { get; set; }
        public List<string> InstallmentPaymentStatus { get; set; }
    }
}


