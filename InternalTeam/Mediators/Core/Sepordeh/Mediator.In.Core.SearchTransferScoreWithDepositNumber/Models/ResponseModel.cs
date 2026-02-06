using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchTransferScoreWithDepositNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.score.TransferScoreServiceVO")]
    public class TransferScoreServiceVO
    {
        [XmlElement(ElementName = "requesterPersonnelCode")]
        public string RequesterPersonnelCode { get; set; }
        [XmlElement(ElementName = "sourceDepositNumber")]
        public string SourceDepositNumber { get; set; }
        [XmlElement(ElementName = "sourceCustomerName")]
        public string SourceCustomerName { get; set; }
        [XmlElement(ElementName = "destDepositNumber")]
        public string DestDepositNumber { get; set; }
        [XmlElement(ElementName = "destCustomerName")]
        public string DestCustomerName { get; set; }
        [XmlElement(ElementName = "scoreStorageType")]
        public string ScoreStorageType { get; set; }
        [XmlElement(ElementName = "personnelCode")]
        public string PersonnelCode { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "operation")]
        public string Operation { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "remainingDepositScore")]
        public string RemainingDepositScore { get; set; }
        [XmlElement(ElementName = "transferScore")]
        public string TransferScore { get; set; }
        [XmlElement(ElementName = "preferredRate")]
        public string PreferredRate { get; set; }
        [XmlElement(ElementName = "duration")]
        public string Duration { get; set; }
        [XmlElement(ElementName = "standardRate")]
        public string StandardRate { get; set; }
        [XmlElement(ElementName = "depositScore")]
        public string DepositScore { get; set; }
        [XmlElement(ElementName = "totalRate")]
        public string TotalRate { get; set; }
        [XmlElement(ElementName = "rate")]
        public string Rate { get; set; }
    }

    [XmlRoot(ElementName = "transferScoreServiceVOList")]
    public class TransferScoreServiceVOList
    {
        [XmlElement(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.score.TransferScoreServiceVO")]
        public List<TransferScoreServiceVO> TransferScoreServiceVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.score.TransferScoreResultServiceVO")]
    public class TransferScoreResultServiceVO
    {
        [XmlElement(ElementName = "transferScoreServiceVOList")]
        public TransferScoreServiceVOList TransferScoreServiceVOList { get; set; }
        [XmlElement(ElementName = "overallCount")]
        public string OverallCount { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

}


