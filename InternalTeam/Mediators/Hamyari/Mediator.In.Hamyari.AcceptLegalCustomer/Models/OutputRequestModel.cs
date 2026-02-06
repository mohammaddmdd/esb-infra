using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Hamyari.AcceptLegalCustomer.Models
{
    public class OutputRequestModel
    {
        public string serialNumber { get; set; }
        public long requestVersion { get; set; }
        public string comment { get; set; }
        public string commentForCustomer { get; set; }
        public static string Create(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel()
            {
                comment = inputRequestModel.Comment,
                commentForCustomer = inputRequestModel.CommentForCustomer,
                requestVersion = inputRequestModel.RequestVersion.ToSafeLong(),
                serialNumber = inputRequestModel.SerialNumber,
            }.ToSafeJson();
        }

        public static void AddHeaderItem(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                dispatcherMessage.RequestHeaders.Add("BankerCode", new string[] { requestModel.BankerCode });
            else
                dispatcherMessage.RequestHeaders["BankerCode"] = new[] { requestModel.BankerCode };
        }
    }
}
