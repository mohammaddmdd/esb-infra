using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Mediator.In.ModernBanking.OfflineTransferReport.Models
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
                { "uniqueNumber", inputRequestModel.UniqueNumber },
                { "status", inputRequestModel.Status },
                { "fromDate", $"{ToGregorianDateString(inputRequestModel.FromDate)}T{inputRequestModel.FromTime}" },
                { "toDate", $"{ToGregorianDateString(inputRequestModel.ToDate)}T{inputRequestModel.ToTime}" },
                { "sourceDepositNumber", inputRequestModel.SourceDepositNumber },
                { "pageNumber", inputRequestModel.PageNumber },
                { "pageSize", inputRequestModel.PageSize }
            }
            .ToJson()
            .ConvertToBytes();
        }

        private static string ToGregorianDateString(string date)
        {
            var dateParams = date.Split("/");
            var year = int.Parse(dateParams[0]);
            var month = int.Parse(dateParams[1]);
            var day = int.Parse(dateParams[2]);
            var dateTime = new DateTime(year, month, day, new PersianCalendar());
            return dateTime.ToString("yyyy-MM-dd");
        }
    }
}