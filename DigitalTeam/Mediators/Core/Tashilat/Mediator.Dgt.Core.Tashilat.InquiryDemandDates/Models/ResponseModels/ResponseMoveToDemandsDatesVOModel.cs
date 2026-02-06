using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models.ResponseModels
{
    [XmlRoot(ElementName = "MoveToDemandsDatesVO")]
    public class ResponseMoveToDemandsDatesVO
    {
        [XmlElement(ElementName = "installmentNumber")]
        public string InstallmentNumber { get; set; }

        [XmlElement(ElementName = "moveToDemandsDate")]
        public ResponseMoveToDemandsDate MoveToDemandsDate { get; set; }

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
