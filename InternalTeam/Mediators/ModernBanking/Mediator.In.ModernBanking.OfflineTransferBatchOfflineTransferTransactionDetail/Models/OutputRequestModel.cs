using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.OfflineTransferBatchOfflineTransferTransactionDetail.Models
{
    public class OutputRequestModel
    {
        public static void AddRequestHeaders(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            }
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].FirstOrDefault().ToString() };
            }

            if (!string.IsNullOrEmpty(inputRequestModel.NationalCode))
            {
                if (dispatcherMessage.RequestHeaders.ContainsKey("NationalCode"))
                {
                    dispatcherMessage.RequestHeaders.Remove("NationalCode");
                }
                dispatcherMessage.RequestHeaders.Add("NationalCode", new string[] { inputRequestModel.NationalCode });
            }
        }

        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            return new Dictionary<string, object>
            {
                { "id", inputRequestModel.Id },
                { "pageNumber", inputRequestModel.PageNumber },
                { "pageSize", inputRequestModel.PageSize }
            }
            .ToJson()
            .ConvertToBytes();
        }
    }
}