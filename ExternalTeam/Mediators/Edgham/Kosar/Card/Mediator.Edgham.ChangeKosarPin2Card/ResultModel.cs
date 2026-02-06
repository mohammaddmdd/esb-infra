using Mediator.Edgham.ChangeKosarPin2Card.Helpers;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;


namespace Mediator.Edgham.ChangeKosarPin2Card
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }
        internal static ResultModel CreateResponse(ResponseModel responseModel, Message message, string key, ILogger logger)
        {
            if (message == null)
                return null;

            return new ResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = !string.IsNullOrEmpty(responseModel?.Message) ? responseModel.Message : message.FaMessage,
                ResultData = ResultData.Set(responseModel, key, logger)
            };
        }
    }
    public class ResultData
    {
        public string CVV2 { get; set; }
        public string ExpireDate { get; set; }
        public static ResultData Set(ResponseModel responseModel, string key, ILogger logger)
        {
            if (responseModel == null)
                return null;
            if (string.IsNullOrWhiteSpace(responseModel.CVV2) && string.IsNullOrWhiteSpace(responseModel.ExpireDate))
                return null;

            return new ResultData
            {
                CVV2 = CommonHelper.EncryptCvv2(responseModel.CVV2, key, logger),
                ExpireDate = responseModel.ExpireDate
            };
        }
    }
}
