using System.Xml.Serialization;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.ResponseModelBuilders;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.SearchACHReturnResult")]
    public class ResponseTest
    {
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

        [XmlElement(ElementName = "achAsyncGroupCTServiceVO")]
        public ResponseAchAsyncGroupCTServiceVOTest AchAsyncGroupCTServiceVO { get; set; }
    }
}