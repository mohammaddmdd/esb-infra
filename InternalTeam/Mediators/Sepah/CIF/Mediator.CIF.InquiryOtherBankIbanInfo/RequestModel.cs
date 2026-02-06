using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;
using System.Xml.Linq;

namespace Mediator.CIF.InquiryOtherBankIbanInfo
{
    public class RequestModel
    {
        [Description("شناسه ورود")]
        public string SessionId { get; set; }
        [Description("شماره شبا مقصد")]
        public string DestAcc { get; set; }
        [Description("شناسه واریز")]
        public string SpecialNumber { get; set; }
        public static RequestModel Set(XElement model)
        {
            if (model == null)
                return null;

            return new RequestModel
            {
                SessionId = model.GetXmlPropValue("arg0"),
                DestAcc = model.GetXmlPropValue("arg1"),
                SpecialNumber = model.GetXmlPropValue("arg2")
            };
        }
    }   
}
