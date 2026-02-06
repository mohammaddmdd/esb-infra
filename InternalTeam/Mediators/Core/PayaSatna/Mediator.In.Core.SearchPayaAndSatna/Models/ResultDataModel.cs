using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchPayaAndSatna.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel is null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.AchSatnaRequestResultVOs.ACHSatnaRequestResultVO.Select(item => new ResultData
                {
                    EndToEndId = item.EndToEndId,
                    ErrorMessage = item.ErrorMessage,
                    Status = item.Status,
                    RequestType = item.RequestType,
                    TransactionId = item.TransactionId
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string EndToEndId { get; set; }
        public string ErrorMessage { get; set; }
        public string Status { get; set; }
        public string RequestType { get; set; }
        public string TransactionId { get; set; }
    }
}