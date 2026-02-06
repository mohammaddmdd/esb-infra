
using Newtonsoft.Json;
using System.Collections.Generic;
using Message = ServiceBus.ApiGateway.Core.Business.Models.Message;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Wallet.TransferComplete.Models.SubModels;

namespace Mediator.Ex.Wallet.TransferComplete.Models
{
    public interface IResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

    }

    public class Result : IResult
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Create(Message message)
        {
            if (message is null) return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };
        }
    }
}
