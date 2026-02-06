using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models
{
    public interface IResponseTest
    {

    }
    #region SUCCESS RESPONSE
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class SuccessResponseTest : IResponseTest
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public SuccessBodyTest Body { get; set; }
    }
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class SuccessBodyTest
    {
        [XmlElement(ElementName = "GetFollowCDResponse", Namespace = "http://tempuri.org/")]
        public SuccessGetFollowCDResponseTest GetFollowCDResponse { get; set; }
    }
    [XmlRoot(ElementName = "GetFollowCDResponse", Namespace = "http://tempuri.org/")]
    public class SuccessGetFollowCDResponseTest
    {
        [XmlElement(ElementName = "GetFollowCDResult", Namespace = "http://tempuri.org/")]
        public SuccessGetFollowCDResultTest GetFollowCDResult { get; set; }
    }
    [XmlRoot(ElementName = "GetFollowCDResult", Namespace = "http://tempuri.org/")]
    public class SuccessGetFollowCDResultTest
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ReturnValue { get; set; }
    }
    #endregion
    #region UNSUCCESS RESPONSE
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class FailedResponseTest : IResponseTest
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public FailedBodyTest Body { get; set; }
    }
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class FailedBodyTest
    {
        [XmlElement(ElementName = "GetFollowCDResponse", Namespace = "http://tempuri.org/")]
        public FailedGetFollowCDResponseTest GetFollowCDResponse { get; set; }
    }
    [XmlRoot(ElementName = "GetFollowCDResponse", Namespace = "http://tempuri.org/")]
    public class FailedGetFollowCDResponseTest
    {
        [XmlElement(ElementName = "GetFollowCDResult", Namespace = "http://tempuri.org/")]
        public FailedGetFollowCDResultTest GetFollowCDResult { get; set; }
    }
    [XmlRoot(ElementName = "GetFollowCDResult", Namespace = "http://tempuri.org/")]
    public class FailedGetFollowCDResultTest
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public ErrorsTest Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public ReturnValueTest ReturnValue { get; set; }
    }
    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class ErrorsTest
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public List<ErrorTest> Error { get; set; }
    }
    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class ErrorTest
    {
        [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ErrorCd { get; set; }
        [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ErrorDsc { get; set; }
    }
    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class ReturnValueTest
    {
        [XmlAttribute(AttributeName = "nil", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string Nil { get; set; }
    }
    #endregion
}
