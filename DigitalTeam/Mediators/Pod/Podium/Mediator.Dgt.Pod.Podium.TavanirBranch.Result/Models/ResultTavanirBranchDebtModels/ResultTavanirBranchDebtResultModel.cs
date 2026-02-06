using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Dgt.Pod.Podium.TavanirBranch.Result.Models.ResultTavanirBranchInfoModels
{
    public class ResultTavanirBranchDebt
    {


        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultTavanirBranchDebtResultData ResultData { get; set; }


    }
}
