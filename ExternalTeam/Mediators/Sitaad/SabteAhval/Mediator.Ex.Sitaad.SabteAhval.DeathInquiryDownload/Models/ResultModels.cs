using ResultData = Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Models.SubModels;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryDownload.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, DownloadResult response = null)
        {
            if (message == null) return null;
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
