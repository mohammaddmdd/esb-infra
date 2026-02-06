using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Linq;

namespace Mediator.In.CI.IntlAccMoneyGroupXferReq.Start.Models
{
    public class OutputRequest
    {
        public static InputRequestModel Create(XElement element)
        {
            var xElement = XElement.Parse(XElement.Parse(XElement.Parse(element.LastNode.ToString()).LastNode.ToString()).LastNode.ToString());
            InputRequestModel inputRequestModel = new()
            {
                GateIndex = xElement.GetXmlPropValue("gateIndex"),
                GateType = xElement.GetXmlPropValue("gateType"),
                SourceAccountNumber = xElement.GetXmlPropValue("sourceAccountNumber"),
                SourceAccountType = xElement.GetXmlPropValue("sourceAccountType"),
                TotalAmount = xElement.GetXmlPropValue("totalAmount"),
                TransactionDate = xElement.GetXmlPropValue("transactionDate"),
                TransactionTime = xElement.GetXmlPropValue("transactionTime"),
                DestinationTransferInfoList = xElement.Elements("destinationTransferInfoList").Select(x => new DestinationTransferInfoList
                {
                    DestinationAccountNumber = x.GetXmlPropValue("destinationAccountNumber"),
                    DestinationAccountType = x.GetXmlPropValue("destinationAccountType"),
                    GateSequence = x.GetXmlPropValue("gateSequence"),
                    OptionalDescription = x.GetXmlPropValue("optionalDescription"),
                    SpecialNumber = x.GetXmlPropValue("specialNumber"),
                    TransactionAmount = x.GetXmlPropValue("transactionAmount")
                }).ToList()
            };
            return inputRequestModel;
        }
    }
}
