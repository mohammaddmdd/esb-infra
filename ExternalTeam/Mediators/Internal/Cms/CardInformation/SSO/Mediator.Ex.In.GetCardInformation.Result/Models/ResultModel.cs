using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.In.GetCardInformation.Result.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class FailedResult : Result
    {
        public static FailedResult Set(CardInfoResponse infoResponse)
        {
            if (infoResponse == null)
                return null;

            return new FailedResult()
            {
                RsCode = infoResponse.RsCode,
                IsSuccess = false,
                Message = infoResponse.Message,
            };
        }
    }

    public class SuccessResult : Result
    {
        public ResultData ResultData { get; set; }
        public static SuccessResult Set(Message message, CardAuthenticateResponse authResponse, CardInfoResponse infoResponse)
        {
            if (message == null || authResponse == null || infoResponse == null)
                return null;

            return new SuccessResult()
            {
                RsCode = message.RsCode,
                IsSuccess = true,
                Message = message.FaMessage,
                ResultData = ResultData.Set(authResponse, infoResponse)
            };
        }
    }

    public class ResultData
    {
        public string RefrenceNumber { get; set; }
        public string SeqNumber { get; set; }
        public string TransDate { get; set; }
        public int Pin2ValidationType { get; set; }
        public string CustomerFullName { get; set; }
        public string CardState { get; set; }
        public string MainAccountNumber { get; set; }
        public string AccountType { get; set; }
        public string NationalCode { get; set; }
        public string Mobile { get; set; }
        public string CardType { get; set; }
        public string CardOwnerCustomerNumber { get; set; }
        public string CardHolderCustomerNumber { get; set; }
        public List<string> SubAccountNumbers { get; set; }

        public static ResultData Set(CardAuthenticateResponse authResponse, CardInfoResponse infoResponse)
        {
            if (authResponse == null || infoResponse == null)
                return null;

            return new ResultData()
            {
                RefrenceNumber = authResponse.RefrenceNumber,
                SeqNumber = authResponse.SeqNumber,
                TransDate = authResponse.TransDate,
                Pin2ValidationType = authResponse.AppliedPinValidationType,
                AccountType = infoResponse.ResultData?.AccountType,
                CardHolderCustomerNumber = infoResponse.ResultData?.CardHolderCustomerNumber,
                CardOwnerCustomerNumber = infoResponse.ResultData?.CardOwnerCustomerNumber,
                CardState = infoResponse.ResultData?.CardState,
                CardType = infoResponse.ResultData?.CardType,
                CustomerFullName = infoResponse.ResultData?.CustomerFullName,
                MainAccountNumber = infoResponse.ResultData?.MainAccountNumber,
                Mobile = infoResponse.ResultData?.Mobile,
                NationalCode = infoResponse.ResultData?.NationalCode,
                SubAccountNumbers = infoResponse.ResultData?.SubAccountNumbers?.Select(s=>s.SubAccountNumber)?.ToList()
            };
        }
    }
}
