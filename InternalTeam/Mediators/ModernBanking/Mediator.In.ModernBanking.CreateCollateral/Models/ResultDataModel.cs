using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CreateCollateral.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(List<ResponseModel> responseModel)
        {
            if (responseModel == null || !responseModel.Any())
            {
                return null;
            }


            return new ResultDataModel
            {
                Result = responseModel.Select(item => new ResultData
                {
                    TrackingCode = item.TrackingCode,
                    UniqueNumber = item.UniqueNumber,
                    Link = item.Link
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {

        public string TrackingCode { get; set; }

        public string UniqueNumber { get; set; }

        public string Link { get; set; }
    }
}
