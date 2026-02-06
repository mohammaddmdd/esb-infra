using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Sayah.GetFollowCD.Models
{
    public interface IResponse
    {

    }

    //Succes Response Model
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class SuccessResponse : IResponse
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public SuccessBody Body { get; set; }
        [XmlAttribute(AttributeName = "s", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string S { get; set; }
    }
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class SuccessBody
    {
        [XmlElement(ElementName = "GetFollowCDResponse", Namespace = "http://tempuri.org/")]
        public SuccessGetFollowCDResponse GetFollowCDResponse { get; set; }
    }
    [XmlRoot(ElementName = "GetFollowCDResponse", Namespace = "http://tempuri.org/")]
    public class SuccessGetFollowCDResponse
    {
        [XmlElement(ElementName = "GetFollowCDResult", Namespace = "http://tempuri.org/")]
        public SuccessGetFollowCDResult GetFollowCDResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }
    [XmlRoot(ElementName = "GetFollowCDResult", Namespace = "http://tempuri.org/")]
    public class SuccessGetFollowCDResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ReturnValue { get; set; }
        [XmlAttribute(AttributeName = "a", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string A { get; set; }
        [XmlAttribute(AttributeName = "i", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string I { get; set; }
    }

    //Failed Response model

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class FailedResponse : IResponse
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public FailedBody Body { get; set; }
        [XmlAttribute(AttributeName = "s", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string S { get; set; }
    }
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class FailedBody
    {
        [XmlElement(ElementName = "GetFollowCDResponse", Namespace = "http://tempuri.org/")]
        public FailedGetFollowCDResponse GetFollowCDResponse { get; set; }
    }
    [XmlRoot(ElementName = "GetFollowCDResponse", Namespace = "http://tempuri.org/")]
    public class FailedGetFollowCDResponse
    {
        [XmlElement(ElementName = "GetFollowCDResult", Namespace = "http://tempuri.org/")]
        public FailedGetFollowCDResult GetFollowCDResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }
    [XmlRoot(ElementName = "GetFollowCDResult", Namespace = "http://tempuri.org/")]
    public class FailedGetFollowCDResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public Errors Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public ReturnValue ReturnValue { get; set; }
        [XmlAttribute(AttributeName = "a", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string A { get; set; }
        [XmlAttribute(AttributeName = "i", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string I { get; set; }
    }
    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class Errors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public List<Error> Error { get; set; }
    }
    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class Error
    {
        [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ErrorCd { get; set; }
        [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ErrorDsc { get; set; }
    }
    [XmlRoot(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class ReturnValue
    {
        [XmlAttribute(AttributeName = "nil", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string Nil { get; set; }
    }
}
