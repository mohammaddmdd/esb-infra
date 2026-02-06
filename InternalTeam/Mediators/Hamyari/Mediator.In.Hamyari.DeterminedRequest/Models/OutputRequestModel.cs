using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Hamyari.DeterminedRequest.Models
{
    public class OutputRequestModel
    {
        public string serialNumber { get; set; }
        public string newHamyarCode { get; set; }
        public long requestVersion { get; set; }
        public string newProjectCode { get; set; }

        public static string Create(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel()
            {
                serialNumber = inputRequestModel.SerialNumber,
                newHamyarCode = inputRequestModel.NewHamyarCode,
                requestVersion = inputRequestModel.RequestVersion.ToSafeLong(),
                newProjectCode = inputRequestModel.NewProjectCode,
            }.ToSafeJson();
        }

        public static void AddHeaderItem(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                dispatcherMessage.RequestHeaders.Add("BankerCode", new string[] { requestModel.BankerCode });
            else
                dispatcherMessage.RequestHeaders["BankerCode"] = new[] { requestModel.BankerCode };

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
}

