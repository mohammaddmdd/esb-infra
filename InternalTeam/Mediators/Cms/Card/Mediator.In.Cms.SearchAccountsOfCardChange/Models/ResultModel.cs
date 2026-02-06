using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.SearchAccountsOfCardChange.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
       
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isSuccess ? ResultData.Set(responseModel) : null
            }.ToJson();
        }
    }
    public class ResultData
        {
            public List<ResultDataModel> Result { get; set; }
            public static ResultData Set(ResponseModel responseModel)
            {
                return new ResultData { Result = ResultDataModel.Set(responseModel) };
            }
        }

        public class ResultDataModel
        {
            public string CardNumber { get; set; }
            public string PersonnelName { get; set; }
            public string ApplyDate { get; set; }
            public string ApplyTime { get; set; }
            public string OldMainAccount { get; set; }
            public string NewMainAccount { get; set; }
            public List<string> DeletedSubsidiaryAccountList { get; set; }
            public List<string> AddedSubsidiaryAccountList { get; set; }

            public static List<ResultDataModel> Set(ResponseModel responseModel)
            {
                return responseModel?.AccountsOfCardChangeReportVOService?.AccountsOfCardChangeReportVOService?.Select(x => new ResultDataModel
                {
                    CardNumber = x.CardPAN,
                    PersonnelName = x.PersonnelName,
                    ApplyDate = x.ApplyDate,
                    ApplyTime = x.ApplyTime,
                    OldMainAccount = x.OldMainAccountStr,
                    NewMainAccount = x.NewMainAccountStr,
                    DeletedSubsidiaryAccountList = x.DeletedSubsidiaryAccountStrList?.String,
                    AddedSubsidiaryAccountList = x.AddedSubsidiaryAccountStrList?.String

                }).ToList();
            }
        }

   
}
