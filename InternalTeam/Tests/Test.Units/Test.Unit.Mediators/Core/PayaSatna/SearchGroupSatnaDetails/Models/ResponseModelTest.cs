using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Models
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.SearchAsyncGroupC2CServiceVO")]
    public class SearchAsyncGroupC2CServiceVO
    {
        [XmlElement(ElementName = "userReferenceNumber")]
        public string UserReferenceNumber { get; set; }

        [XmlElement(ElementName = "cost")]
        public string Cost { get; set; }

        [XmlElement(ElementName = "recieverDepositNumber")]
        public string RecieverDepositNumber { get; set; }

        [XmlElement(ElementName = "statusValue")]
        public string StatusValue { get; set; }

        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }

        [XmlElement(ElementName = "isSuccess")]
        public bool IsSuccess { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
    }

    [XmlRoot(ElementName = "satnaAsyncGroupC2CServiceVO")]
    public class SatnaAsyncGroupC2CServiceVO
    {
        [XmlElement(ElementName = "com.fanap.business.satna.valueobjects.SearchAsyncGroupC2CServiceVO")]
        public List<SearchAsyncGroupC2CServiceVO> SearchAsyncGroupC2CServiceVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.C2CReturnVOs")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "satnaAsyncGroupC2CServiceVO")]
        public SatnaAsyncGroupC2CServiceVO SatnaAsyncGroupC2CServiceVO { get; set; }

        [XmlElement(ElementName = "count")]
        public string Count { get; set; }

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
