using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.FullBlockDeposit.Start.Models
{
    public class LetterInfo
    {
        public int LetterIdentifier { get; set; }
    }

    public class Result
    {
        public LetterInfo LetterInfo { get; set; }
    }

    public class ResultData
    {
        public Result Result { get; set; }
    }

    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }
    }
}