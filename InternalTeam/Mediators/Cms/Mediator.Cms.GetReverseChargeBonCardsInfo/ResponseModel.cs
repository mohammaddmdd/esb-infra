using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Cms.GetReverseChargeBonCardsInfo
{

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo")]
    public class ReverseChargeBonCardInfo
    {
        [XmlElement(ElementName = "cardPAN")]
        public string CardPan { get; set; }
        [XmlElement(ElementName = "reverseChargeState")]
        public int ReverseChargeState { get; set; }
        [XmlElement(ElementName = "trxNumber")]
        public string TrxNumber { get; set; }
        [XmlElement(ElementName = "cardState")]
        public int CardState { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
    }

    [XmlRoot(ElementName = "resultVO")]
    public class ResultVO
    {
        public string OrganizationName { get; set; }
        public int OrganizationCode { get; set; }

        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo")]
        public List<ReverseChargeBonCardInfo> Result { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "resultVO")]
        public ResultVO ResultData { get; set; }
        [XmlElement(ElementName = "organizationName")]
        public string OrganizationName { get; set; }
        [XmlElement(ElementName = "organizationCode")]
        public int OrganizationCode { get; set; }
    }
}


