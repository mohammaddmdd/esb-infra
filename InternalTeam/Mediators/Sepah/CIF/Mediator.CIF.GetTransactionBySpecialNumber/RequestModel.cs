using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Linq;

namespace Mediator.CIF.GetTransactionBySpecialNumber
{
    public class RequestModel
    {
        public string SessionId { get; set; }
        public string AccountType { get; set; }
        public string AccountNumber { get; set; }
        public string SpecialNumber { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }

        public static RequestModel Set(XElement model)
        {
            if (model == null)
                return null;

            return new RequestModel
            {
                SessionId = model.GetXmlPropValue("arg0"),
                AccountType = model.GetXmlPropValue("arg1"),
                AccountNumber = model.GetXmlPropValue("arg2"),
                SpecialNumber = model.GetXmlPropValue("arg3"),
                DateFrom = model.GetXmlPropValue("arg4"),
                DateTo = model.GetXmlPropValue("arg5")
            };
        }
    }
}
