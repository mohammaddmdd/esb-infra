using System.Xml.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CI.IntlAccMoneyXferReq
{
    public class internalMoneyTransferRequest
    {
        public internalMoneyTransferRequest(XElement element)
        {
            destinationIBAN = element.GetXmlPropValue("destinationIBAN");
            optionalDescription = element.GetXmlPropValue("optionalDescription");
            sourceIBAN = element.GetXmlPropValue("sourceIBAN");
            specialNumber = element.GetXmlPropValue("specialNumber");
            transactionAmount = long.TryParse(element.GetXmlPropValue("transactionAmount"), out long _transactionAmount) ? _transactionAmount : (long?)null;
            transactionDate = int.TryParse(element.GetXmlPropValue("transactionDate"), out int _transactionDate) ? _transactionDate : (int?)null;
            transactionTime = int.TryParse(element.GetXmlPropValue("transactionTime"), out int _transactionTime) ? _transactionTime : (int?)null;
        }
        public string TransactionId { get; set; }
        public string destinationIBAN { get; set; }
        public string optionalDescription { get; set; }
        public string sourceIBAN { get; set; }
        public string specialNumber { get; set; }
        public long? transactionAmount { get; set; }
        public int? transactionDate { get; set; }
        public int? transactionTime { get; set; }

        public bool IsValid()
        {
            return transactionAmount.HasValue &&
                !string.IsNullOrWhiteSpace(destinationIBAN) &&
                !string.IsNullOrWhiteSpace(sourceIBAN) &&
                transactionDate.HasValue;
        }
    }
}
