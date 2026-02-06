using Mediator.IPG.Report.DbLayer.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ResultDataModel = Mediator.IPG.Report.Models.SubModels.ResultData;

namespace Mediator.IPG.Report.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }        
        
        public List<ResultDataModel> ResultData { get; set; }

        public static Result Create(Message message, List<IpgTransaction> response, bool isTransactionRevesed)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = response.Any() ? response.Where(a => a.TransKind < 2000).Select(s => ResultDataModel.Create(s, isTransactionRevesed)).ToList() : null,
            };
        }

        public static Result Create(Message message)
        {
            if (message == null)
                return null;

            return new Result()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = null
            };
        }
    }
}
