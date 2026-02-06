using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.CoreModels;

namespace BTM.ApplicationService.Temp.ResponseModels
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.DepositScoreUsageVO")]
    public class ScoreUsageReverseResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }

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