using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResponseModels;
using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResultModels;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }
        public int? Count { get; set; }
        public string Ott { get; set; }
        public ResultPodValidationAccount Result { get; set; }

        public static ResultData Create(Response response, ResponseMetaData responseMetaData)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultPodValidationAccount.Create(response.Result, responseMetaData)
            };
        }
    }
}