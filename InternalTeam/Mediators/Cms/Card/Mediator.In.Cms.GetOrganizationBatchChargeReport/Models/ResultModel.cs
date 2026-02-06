using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.GetOrganizationBatchChargeReport.Models
{
    public class EsbResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new EsbResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = responseModel == null ? null : ResultDataModel.Set(responseModel)
            }.ToJson();
        }
    }

    public class ResultDataModel
    {
        public string OrganizationName { get; set; }
        public List<ResultModel> Result { get; set; }

        internal static ResultDataModel Set(ResponseModel responseModel)
        {
            return new ResultDataModel
            {
                OrganizationName = responseModel.OrganizationName,
                Result = ResultModel.Set(responseModel.BatchChargeList)
            };
        }
    }

    public class ResultModel
    {
        public string BatchId { get; set; }
        public string TotalAmount { get; set; }
        public string ApplyDate { get; set; }
        public string ApplyTime { get; set; }
        public string AccountNumber { get; set; }
        public string AccountTypeDesc { get; set; }

        internal static List<ResultModel> Set(BatchChargeList batchChargeList)
        {
            return batchChargeList?.OrganizationBatchCharge?.Select(item => new ResultModel
            {
                BatchId = item.BatchId,
                TotalAmount = item.TotalAmount,
                ApplyDate = item.ApplyDate,
                ApplyTime = item.ApplyTime,
                AccountNumber = item.AccountNumber,
                AccountTypeDesc = item.AccountTypeDesc
            }).ToList();
        }
    }
}
