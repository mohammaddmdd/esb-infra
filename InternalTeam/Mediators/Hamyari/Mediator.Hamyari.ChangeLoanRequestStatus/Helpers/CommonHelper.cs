using Mediator.Hamyari.ChangeLoanRequestStatus.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Hamyari.ChangeLoanRequestStatus.Helpers
{
    public class CommonHelper
    {
        public static async Task<List<ErrorItem>> IsBadRequest(InputRequestModel requestItem, List<string> statusList, DispatcherMessage dispatcherMessage)
        {
            var errors = new List<ErrorItem>();
            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
            {
                if (string.IsNullOrEmpty(requestItem.CustomerNumber) || string.IsNullOrEmpty(requestItem.PanelType))
                {
                    errors.Add(new ErrorItem() { Code = 1038, ParamName = "CustomerNumber-PanelType", ParamPath = "CustomerNumber-PanelType" });
                }

                else if (!Enum.IsDefined(typeof(PanelType), requestItem?.PanelType))
                {
                    errors.Add(new ErrorItem() { Code = 1038, ParamName = "PanelType", ParamPath = "PanelType" });
                }
            }
            if (dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
            {
                if (!string.IsNullOrEmpty(requestItem.CustomerNumber) || !string.IsNullOrEmpty(requestItem.PanelType))
                    errors.Add(new ErrorItem() { Code = 1038, ParamName = "CustomerNumber-PanelType", ParamPath = "CustomerNumber-PanelType" });
            }
            if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
            {
                if (!statusList.Contains(requestItem.Status.ToString()))
                { errors.Add(new ErrorItem() { Code = 1038, ParamName = "Status", ParamPath = "Status" }); }
            }

            return errors;
        }

        public static List<ErrorItem> SetErrorList(ErrorResponse response)
        {
            var errorList = new List<ErrorItem>();
            foreach (var error in response.ModelStateErrors)
            {
                if (error.Value?.Count() > 0)
                {
                    errorList.Add(new ErrorItem()
                    {
                        Code = 1038,
                        Desc = error.Value.FirstOrDefault(),
                        ParamName = error.Key,
                        ParamPath = error.Key,
                    });
                }
            }
            return errorList;
        }
    }
}
