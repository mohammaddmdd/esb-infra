using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.SearchCardChangeState.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.Set(responseModel)
            }.ToJson();
        }
    }

    public class ResultData
    {
        public List<Result> Result { get; set; }

        public static ResultData Set(ResponseModel responseModel)
        {
            return responseModel == null ? null : new ResultData
            {
                Result = responseModel.CardStateReportVOService?.CardStateReportVOServiceModel?.Select(item => new Result
                {
                    CardNumber = item.CardPAN,
                    PersonnelUid = item.PersonnelUid,
                    ApplyDate = item.ApplyDate,
                    ApplyTime = item.ApplyTime,
                    NextState = item.NextState,
                    NextStateCaption = item.NextStateCaption,
                    PrevStateCaption = item.PrevStateCaption,
                    ChangeStateCause = item.ChangeStateCause,
                    ChangeStateCauseCaption = item.ChangeStateCauseCaption,
                    PersonnelName = item.PersonnelName
                }).ToList()
            };
        }
    }

    public class Result
    {
        public string CardNumber { get; set; }
        public string PersonnelUid { get; set; }
        public string ApplyDate { get; set; }
        public string ApplyTime { get; set; }
        public int NextState { get; set; }
        public string NextStateCaption { get; set; }
        public string PrevStateCaption { get; set; }
        public int ChangeStateCause { get; set; }
        public string ChangeStateCauseCaption { get; set; }
        public string PersonnelName { get; set; }
    }
}
