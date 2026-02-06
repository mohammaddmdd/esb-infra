using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Collections.Generic;
using System.Xml.Serialization;


namespace Mediator.Ahkam.BlockDepositAmount
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.GeneralVO")]
    public class GeneralVO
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


    public class AhkamError
    {
        public AhkamError()
        {
        }

        public AhkamError(string message, int code)
        {
            ErrorMessage = message;
            ErrorCode = code;
        }

        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }


    }

}