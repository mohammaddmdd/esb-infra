using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Cms.InquiryCreditCard.Models
{
    public interface IResult
    {
        [XmlElement(ElementName = "rsCode")]
        string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        string CoreRSCode { get; set; }
    }

    [Serializable]
    [XmlRoot("com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountResponseVO")]
    public class SuccessResponseModel : IResult
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlArray(ElementName = "inquiryCardAccounts")]
        public List<InquiryCardAccountVO> InquiryCardAccounts { get; set; }
    }

    [Serializable]
    [XmlRoot("com.fanap.cms.service.valueobjects.ResponseVO")]
    public class FailedResponseModel : IResult
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }

    [Serializable]
    [XmlType("com.fanap.ccms.valueobjects.service.response.cardaccountrequest.InquiryCardAccountVO")]
    public class InquiryCardAccountVO
    {
        [XmlElement(ElementName = "cardIssuanceRequestDate")]
        public string CardIssuanceRequestDate { get; set; }
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
        [XmlElement(ElementName = "cardAccountState")]
        public string CardAccountState { get; set; }
        [XmlElement(ElementName = "cardAccountExpireDate")]
        public string CardAccountExpireDate { get; set; }
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "cardIssuanceState")]
        public string CardIssuanceState { get; set; }
        [XmlElement(ElementName = "cardExpireDate")]
        public string CardExpireDate { get; set; }
        [XmlElement(ElementName = "errorMsg")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "cardAccountStateCode")]
        public string CardAccountStateCode { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string ErrorCode { get; set; }

    }
}
