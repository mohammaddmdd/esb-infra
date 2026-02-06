using System.Xml.Serialization;

namespace Mediator.In.Ach.SearchGroupPayaDetailsFromCore.Models.ResponseModels
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO")]
    public class ResponseSearchAsyncGroupCTServiceVO
    {
        [XmlElement(ElementName = "endNew")]
        public string EndNew { get; set; }

        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "accsheb")]
        public string Accsheb { get; set; }

        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }

        [XmlElement(ElementName = "newFormatState")]
        public string NewFormatState { get; set; }

        [XmlElement(ElementName = "isSuccess")]
        public string IsSuccess { get; set; }

        [XmlElement(ElementName = "srcTMBillNumber")]
        public string SrcTMBillNumber { get; set; }

        
    }
}