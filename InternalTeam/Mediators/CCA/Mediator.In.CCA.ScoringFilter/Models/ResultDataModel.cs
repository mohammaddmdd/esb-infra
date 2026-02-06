using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.ScoringFilter.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(List<ResponseModel> responseModel)
        {
            if (responseModel == null || !responseModel.Any())
                return null;

            return new ResultDataModel
            {
                Result = responseModel
                .Select(r => new Result
                {
                    Status = r.Status,
                    InternalStatus = r.InternalStatus,
                    SuccessResult = r.SuccessResult,
                    InProgressResult = r.InProgressResult,
                    FailedResult = r.FailedResult
                }).ToList()
            };
        }
        }
    public class Result
    {
        public string Status { get; set; }
        public string InternalStatus { get; set; }
        public SuccessResult SuccessResult { get; set; }
        public InProgressResult InProgressResult { get; set; }
        public FailedResult FailedResult { get; set; }
    }
}
