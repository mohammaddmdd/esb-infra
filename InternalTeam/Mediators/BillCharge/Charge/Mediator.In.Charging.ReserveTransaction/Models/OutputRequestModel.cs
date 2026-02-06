 
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.In.Charging.ReserveTransaction.Models
{
    public class OutputRequestModel
    {
        private const int chargeProductId = 2;

        public string Sender { get; set; }
        public string Guid { get; set; }
        public int ProductId { get; set; }
        public string CompanyCode { get; set; }
        public int ChargeCount { get; set; }
        public long ChargeAmt { get; set; }
        public string TransactionId { get; set; }

        public static OutputRequestModel Create(InputRequestModel inputRequestModel,DispatcherMessage dispatcherMessage)
        {
            string guid;

            if (dispatcherMessage.GetExtraValues().ContainsKey("guid"))
                guid = dispatcherMessage.GetExtraValue<string>("guid");
            else if (string.IsNullOrWhiteSpace(inputRequestModel.ClientGuid))
                guid = DateTime.Now.ToString("yyyyMMddHHmmssfff") + System.Guid.NewGuid().ToString().Replace("-", "");
            else
                guid = inputRequestModel.ClientGuid;

            if (!dispatcherMessage.GetExtraValues().ContainsKey("guid"))
                dispatcherMessage.SetExtraValue("guid", guid);

            var outputRequestModel = new OutputRequestModel() {
                Guid = dispatcherMessage.ApiOptions["BillChargeUsername"] + guid,
                Sender = dispatcherMessage.StaticValues["BillChargeSender"],
                ProductId = chargeProductId,
                CompanyCode = inputRequestModel.CompanyCode,
                ChargeAmt = inputRequestModel.ChargeAmt,
                ChargeCount = inputRequestModel.ChargeCount
            };
           
            var req = outputRequestModel.ToSafeJson();
            dispatcherMessage.SecondaryBodyBytes = Encoding.UTF8.GetBytes(req);

            outputRequestModel.TransactionId = inputRequestModel.TransactionId;

            return outputRequestModel;
        }
    }
}
