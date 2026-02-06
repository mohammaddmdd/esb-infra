using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;
namespace Mediator.In.Core.PrintLoanContract.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.medad.PrintLoanContractVO")]
    public class PrintLoanContractVO : GeneralVO
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
    }
}
