using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Cms.SearchCardChangeState.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardStateReportVOService")]
    public class CardStateReportVOServiceModel
    {
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "personnelUid")]
        public string PersonnelUid { get; set; }
        [XmlElement(ElementName = "applyDate")]
        public string ApplyDate { get; set; }
        [XmlElement(ElementName = "applyTime")]
        public string ApplyTime { get; set; }
        [XmlElement(ElementName = "nextState")]
        public int NextState { get; set; }
        [XmlElement(ElementName = "nextStateCaption")]
        public string NextStateCaption { get; set; }
        [XmlElement(ElementName = "prevStateCaption")]
        public string PrevStateCaption { get; set; }
        [XmlElement(ElementName = "changeStateCause")]
        public int ChangeStateCause { get; set; }
        [XmlElement(ElementName = "changeStateCauseCaption")]
        public string ChangeStateCauseCaption { get; set; }
        [XmlElement(ElementName = "personnelName")]
        public string PersonnelName { get; set; }
    }

    [XmlRoot(ElementName = "cardStateReportVOService")]
    public class CardStateReportVOService
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.CardStateReportVOService")]
        public List<CardStateReportVOServiceModel> CardStateReportVOServiceModel { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardStateReportListVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "serviceRsCode")]
        public string ServiceRsCode { get; set; }
        [XmlElement(ElementName = "serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "cardStateReportVOService")]
        public CardStateReportVOService CardStateReportVOService { get; set; }
    }
}