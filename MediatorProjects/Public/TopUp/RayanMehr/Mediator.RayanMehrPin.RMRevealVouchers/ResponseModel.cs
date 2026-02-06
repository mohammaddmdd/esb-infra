using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.RayanMehrPin.RMRevealVouchers
{
    [XmlRoot(ElementName = "Timestamp", Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")]
    public class Timestamp
    {
        [XmlElement(ElementName = "Created", Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")]
        public string Created { get; set; }
        [XmlElement(ElementName = "Expires", Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")]
        public string Expires { get; set; }
    }

    [XmlRoot(ElementName = "Security", Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")]
    public class Security
    {
        [XmlElement(ElementName = "Timestamp", Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")]
        public Timestamp Timestamp { get; set; }
        [XmlAttribute(AttributeName = "mustUnderstand", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public string MustUnderstand { get; set; }
    }

    [XmlRoot(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Header
    {
        [XmlElement(ElementName = "Security", Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd")]
        public Security Security { get; set; }
    }

    [XmlRoot(ElementName = "Voucher", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity")]
    public class Voucher
    {
        [XmlElement(ElementName = "Pin", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity")]
        public string Pin { get; set; }
        [XmlElement(ElementName = "Serial", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity")]
        public string Serial { get; set; }
    }

    [XmlRoot(ElementName = "Vouchers", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
    public class Vouchers
    {
        [XmlElement(ElementName = "Voucher", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.Entity")]
        public List<Voucher> Voucher { get; set; }
    }

    [XmlRoot(ElementName = "RevealVouchersResult", Namespace = "http://tempuri.org/")]
    public class RevealVouchersResult
    {
        [XmlElement(ElementName = "ResultCode", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
        public int ResultCode { get; set; }
        [XmlElement(ElementName = "StatusCode", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
        public int StatusCode { get; set; }
        [XmlElement(ElementName = "TransactionId", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
        public long TransactionId { get; set; }
        [XmlElement(ElementName = "Vouchers", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
        public Vouchers Vouchers { get; set; }
    }

    [XmlRoot(ElementName = "RevealVouchersResponse", Namespace = "http://tempuri.org/")]
    public class RevealVouchersResponse
    {
        [XmlElement(ElementName = "RevealVouchersResult", Namespace = "http://tempuri.org/")]
        public RevealVouchersResult RevealVouchersResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "RevealVouchersResponse", Namespace = "http://tempuri.org/")]
        public RevealVouchersResponse RevealVouchersResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Header Header { get; set; }
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
