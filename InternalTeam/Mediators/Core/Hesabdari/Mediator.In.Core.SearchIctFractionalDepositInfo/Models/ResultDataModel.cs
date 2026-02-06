using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchIctFractionalDepositInfo.Models
{
    public class ResultDataModel
    {
        public long TotalCount { get; set; }
        public List<IctFractionalDepositInfoReturn> Result { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                TotalCount = responseModel.TotalCount.ToSafeLong(),
                Result = responseModel.IctFractionalDepositInfoReturnVOs?.ICTFractionalDepositInfoReturnVO.Count == 0 ? null : responseModel.IctFractionalDepositInfoReturnVOs?.ICTFractionalDepositInfoReturnVO?.Select(i => new IctFractionalDepositInfoReturn
                {
                    SourceDepositNumber = i.SrcDepositNumber,
                    LastOperationCode = i.LastOperationCode,
                    ApplyDate = i.ApplyDate,
                    RemoveDate = i.RemoveDate,
                    BillNumberFormat = i.BillNumberFormat,
                    DocumentItemCommentFormat = i.DocItemCommentFormat,
                    RequestId = i.RequestId,
                    PspCode = i.PspCode
                }).ToList()
            };
        }
    }

    public class IctFractionalDepositInfoReturn
    {
        public string SourceDepositNumber { get; set; }
        public string LastOperationCode { get; set; }
        public string ApplyDate { get; set; }
        public string RemoveDate { get; set; }
        public string BillNumberFormat { get; set; }
        public string DocumentItemCommentFormat { get; set; }
        public string RequestId { get; set; }
        public string PspCode { get; set; }
    }
}