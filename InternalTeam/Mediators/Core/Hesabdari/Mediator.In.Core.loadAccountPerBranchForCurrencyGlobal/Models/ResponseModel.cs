using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoadAccountPerBranchForCurrencyGlobal.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.LoadAccountPerBranchServiceResponseVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
        [XmlElement(ElementName = "accountTitle")]
        public string AccountTitle { get; set; }

    }
}
