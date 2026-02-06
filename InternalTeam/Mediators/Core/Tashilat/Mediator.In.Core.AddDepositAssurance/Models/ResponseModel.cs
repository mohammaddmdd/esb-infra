using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddDepositAssurance.Models
{
     
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchAssuranceVO")]
    public class ResponseModel:GeneralVO
    {
		[XmlElement(ElementName = "assuranceSerial")]
    public string AssuranceSerial { get; set; }
    }

}
