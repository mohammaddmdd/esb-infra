using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetBoxAmount.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.AuthorityBoxVO")]
    public class AuthorityBoxVO
    {
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }

        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "uid")]
        public string Uid { get; set; }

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

        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "boxes")]
    public class Boxes
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.AuthorityBoxVO")]
        public List<AuthorityBoxVO> AuthorityBoxVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.SearchBoxReturnVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "boxes")]
        public Boxes Boxes { get; set; }
    }
}
