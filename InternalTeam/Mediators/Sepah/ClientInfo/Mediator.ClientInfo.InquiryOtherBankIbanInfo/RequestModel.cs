using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.ComponentModel;
using System.Xml.Linq;
namespace Mediator.ClientInfo.InquiryOtherBankIbanInfo
{
    public class RequestModel
    {

        [Description("شماره شبا مقصد")]
        public string Iban { get; set; }
        [Description("شناسه واریز")]
        public string PaymentId { get; set; }
        public static RequestModel Set(XElement model)
        {
            if (model == null)
                return null;

            return new RequestModel
            {
                Iban = model.GetXmlPropValue("iban"),
                PaymentId = model.GetXmlPropValue("paymentId")
            };
        }
    }
}
