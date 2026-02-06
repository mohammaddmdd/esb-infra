using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Hamyari.GetLegalCustomerInformation.Models
{
    public class OutputRequestModel
    {
        public static void Create(InputRequestModel inputRequestModel, IDispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {{"serialNumber", inputRequestModel?.SerialNumber}};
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
