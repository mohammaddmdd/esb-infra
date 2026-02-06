using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.ResponseModelBuilders
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.SearchAsyncGroupCTServiceVO")]
    public class ResponseSearchAsyncGroupCTServiceVOTest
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
    }
}