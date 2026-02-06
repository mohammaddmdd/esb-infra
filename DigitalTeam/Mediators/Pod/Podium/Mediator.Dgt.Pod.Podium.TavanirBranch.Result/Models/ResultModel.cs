using Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchInfoModels;
using Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;


namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, ResultTavanirLastBillImage LastBillImage, ResultTavanirBranchInfo BranchInfo, ResultTavanirBranchDebt BranchDebt)
        {

            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = true,
                ResultData = ResultData.Create( BranchInfo, BranchDebt, LastBillImage),
            };
        }

    }
}
