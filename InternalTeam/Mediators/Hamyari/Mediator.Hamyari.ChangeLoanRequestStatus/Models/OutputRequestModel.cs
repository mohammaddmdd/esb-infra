using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Hamyari.ChangeLoanRequestStatus.Models
{
    public class OutputRequestModel
    {
        public string serialNumber { get; set; }
        public long requestVersion { get; set; }
        public string comment { get; set; }
        public string commentForCustomer { get; set; }
        public int status { get; set; }
        public static byte[] Create(InputRequestModel requestModel)
        {
            return new OutputRequestModel
            {
                serialNumber = requestModel.SerialNumber,
                requestVersion = requestModel.RequestVersion,
                comment = requestModel.Comment,
                status = requestModel.Status,
                commentForCustomer = requestModel.CommentForCustomer
            }.ToJson().ConvertToBytes();
        }

        public static void AddHeaders(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("ClientIP"))
                dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { requestModel.ClientIp ?? dispatcherMessage.ClientIp });
            else
                dispatcherMessage.RequestHeaders["ClientIP"] = new[] { requestModel.ClientIp ?? dispatcherMessage.ClientIp };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("CustomerNumber"))
                dispatcherMessage.RequestHeaders.Add("CustomerNumber", new string[] { requestModel.CustomerNumber });
            else
                dispatcherMessage.RequestHeaders["CustomerNumber"] = new[] { requestModel.CustomerNumber };

            if (!dispatcherMessage.RequestHeaders.ContainsKey("PanelType"))
                dispatcherMessage.RequestHeaders.Add("PanelType", new string[] { requestModel.PanelType });
            else
                dispatcherMessage.RequestHeaders["PanelType"] = new[] { requestModel.PanelType };
        }
    }
    public class OutputRequestModelWithClientIp : OutputRequestModel
    {
        public string clientIp { get; set; }
    }
}
