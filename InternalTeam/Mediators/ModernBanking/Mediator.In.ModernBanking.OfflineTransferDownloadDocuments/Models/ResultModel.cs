using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.OfflineTransferDownloadDocuments.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataModel ResultData { get; set; }

        public static string Create(Message message, string fileName = null, string fileContent = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(fileName, fileContent)
            }.ToJson();
        }

        public static string Create(Message message, ErrorResponseModel errorResponseModel)
        {
            var errorItems = new List<ErrorItem>();
            foreach (var error in errorResponseModel.Errors)
            {
                foreach (var value in error.Value)
                {
                    errorItems.Add(new ErrorItem
                    {
                        Desc = value,
                        Code = 1038,
                        ParamName = error.Key,
                        ParamPath = error.Key
                    });
                }
            }

            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorItems
            }.ToJson();
        }
    }
}