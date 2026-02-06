using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.TopicRemaining.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.Report
                .Select(item => new ResultData { TotalAmount = item.DataDataSource_TOTAL_AMOUNT_EQ })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string TotalAmount { get; set; }
    }
}
