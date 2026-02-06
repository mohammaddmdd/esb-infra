using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.SamaCheque.SetRule14LetterInfo.Shared;

namespace Mediator.Ex.SamaCheque.SetRule14LetterInfo.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }


        internal static Result Create(SetRule14LetterInfoResult response, Message message, List<ErrorItem> errorList)
        {
            if (message == null || response == null)
                return null;

            return new Result
            {
                IsSuccess=message.RsCode== (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ErrorList = errorList,
                ResultData = message.RsCode == (int)RsCodeType.SuccessResult
                ? SuccessResultData.Create(response)
                : UnsuccessResultData.Create(response)
            };
        }
    }
    
}
