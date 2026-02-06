using ResultData = Mediator.Ex.Nix.TosanSabteAhval.Download.Models.SubModels.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Nix.TosanSabteAhval.Download.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool Issucces { get; set; }

        public ResultData ResultData { get; set; }

        public static Result Create(Message message, result response = null)
        {
            if (message is null)
                return null;
            return new Result
            {
                RsCode = message.RsCode,
                Issucces = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = ResultData.Create(response)
            };
        }
    }
}
