using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.BonyadeShahid.GetIsgrInfo
{

    //[XmlRoot(ElementName = "ErrorCode", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data")]
    //public class ErrorCode
    //{
    //    [XmlAttribute(AttributeName = "nil", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
    //    public string Nil { get; set; }
    //    [XmlAttribute(AttributeName = "xmlns")]
    //    public string Xmlns { get; set; }
    //}

    [XmlRoot(ElementName = "ErrorCode", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data")]
    public class ErrorCode
    {
        [XmlAttribute(AttributeName = "nil", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string Nil { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
        [XmlText]
        public string Text { get; set; }
    }


    [XmlRoot(ElementName = "IsError", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data")]
    public class IsError
    {
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "Message", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data")]
    public class Message
    {
        [XmlAttribute(AttributeName = "nil", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string Nil { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "GetIsgrInfoResult", Namespace = "http://tempuri.org/")]
    public class GetIsgrInfoResult
    {
        [XmlElement(ElementName = "ErrorCode", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data")]
        public ErrorCode ErrorCode { get; set; }
        [XmlElement(ElementName = "IsError", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data")]
        public IsError IsError { get; set; }
        [XmlElement(ElementName = "Message", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.OutService.Contracts.ExternalOrg.Common.Data")]
        public Message Message { get; set; }
        [XmlElement(ElementName = "ApplicantId", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public string ApplicantId { get; set; }
        [XmlElement(ElementName = "CaptivityDurationDays", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public string CaptivityDurationDays { get; set; }
        [XmlElement(ElementName = "FirstName", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "IsAsr", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsAsr { get; set; }
        [XmlElement(ElementName = "IsAsrChild", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsAsrChild { get; set; }
        [XmlElement(ElementName = "IsAsrParent", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsAsrParent { get; set; }
        [XmlElement(ElementName = "IsAsrSibling", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsAsrSibling { get; set; }
        [XmlElement(ElementName = "IsAsrSpouse", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsAsrSpouse { get; set; }
        [XmlElement(ElementName = "IsAzd", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsAzd { get; set; }
        [XmlElement(ElementName = "IsAzdChild", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsAzdChild { get; set; }
        [XmlElement(ElementName = "IsAzdSpouse", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsAzdSpouse { get; set; }
        [XmlElement(ElementName = "IsJbz", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsJbz { get; set; }
        [XmlElement(ElementName = "IsJbzChild", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsJbzChild { get; set; }
        [XmlElement(ElementName = "IsJbzSpouse", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsJbzSpouse { get; set; }
        [XmlElement(ElementName = "IsMfq", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsMfq { get; set; }
        [XmlElement(ElementName = "IsMfqChild", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsMfqChild { get; set; }
        [XmlElement(ElementName = "IsMfqParent", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsMfqParent { get; set; }
        [XmlElement(ElementName = "IsMfqSibling", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsMfqSibling { get; set; }
        [XmlElement(ElementName = "IsMfqSpouse", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsMfqSpouse { get; set; }
        [XmlElement(ElementName = "IsShd", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsShd { get; set; }
        [XmlElement(ElementName = "IsShdChild", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsShdChild { get; set; }
        [XmlElement(ElementName = "IsShdParent", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsShdParent { get; set; }
        [XmlElement(ElementName = "IsShdRelated", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsShdRelated { get; set; }
        [XmlElement(ElementName = "IsShdSibling", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsShdSibling { get; set; }
        [XmlElement(ElementName = "IsShdSpouse", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public bool IsShdSpouse { get; set; }
        [XmlElement(ElementName = "JbzPercent", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public int JbzPercent { get; set; }
        [XmlElement(ElementName = "LastName", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "ParentCaptivityDurationDays", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public int ParentCaptivityDurationDays { get; set; }
        [XmlElement(ElementName = "ParentJbzPercent", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public int ParentJbzPercent { get; set; }
        [XmlElement(ElementName = "SpouseCaptivityDurationDays", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public int SpouseCaptivityDurationDays { get; set; }
        [XmlElement(ElementName = "SpouseJbzPercent", Namespace = "http://schemas.datacontract.org/2004/07/ASM.Sayba.Contracts.Base.Sayba.Infrastructure")]
        public int SpouseJbzPercent { get; set; }
        [XmlAttribute(AttributeName = "a", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string A { get; set; }
        [XmlAttribute(AttributeName = "i", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string I { get; set; }
    }

    [XmlRoot(ElementName = "GetIsgrInfoResponse", Namespace = "http://tempuri.org/")]
    public class GetIsgrInfoResponse
    {
        [XmlElement(ElementName = "GetIsgrInfoResult", Namespace = "http://tempuri.org/")]
        public GetIsgrInfoResult GetIsgrInfoResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetIsgrInfoResponse", Namespace = "http://tempuri.org/")]
        public GetIsgrInfoResponse GetIsgrInfoResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "s", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string S { get; set; }
    }
}
