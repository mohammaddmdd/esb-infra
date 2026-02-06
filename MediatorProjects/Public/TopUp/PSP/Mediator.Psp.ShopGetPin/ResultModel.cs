using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Psp.ShopGetPin
{
    public interface IResultModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class ResultModel : IResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        internal static ResultModel Set(ResponseModel response, Message message, string token, string clientPublicKey, ILogger logger)
        {
            if (message == null)
                return null;
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.RsCode == 0 && !string.IsNullOrEmpty(response?.ResultMsg) ? response.ResultMsg : message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(response, token, clientPublicKey, logger)
            };
        }
    }

    public class ResultData
    {
        public string ResponseTime { get; set; }
        public string InvoiceId { get; set; }
        public List<PinDataObject> PinData { get; set; }
        public static ResultData Set(ResponseModel response, string token, string clientPublicKey, ILogger logger)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                ResponseTime = response.ResponseTime,
                InvoiceId = response.InvoiceId,
                PinData = response.DataList?.Select(s => PinDataObject.Set(s, token, clientPublicKey, logger)).ToList()
            };
        }
    }

    public class PinDataObject
    {
        public string ExpirationDate { get; set; }
        public string Code { get; set; }
        public string SerialNumber { get; set; }

        public static PinDataObject Set(ResponseData response, string token, string clientPublicKey, ILogger logger)
        {
            if (response == null)
                return null;
            return new PinDataObject
            {
                ExpirationDate = response.ExpirationDate,
                Code = CommonHelper.CalculateOutputResponseCode(response.Code, token, clientPublicKey, logger),
                SerialNumber = CommonHelper.EncryptOutputResponseParam(response.SerialNumber, clientPublicKey, logger)
            };
        }
    }
}
