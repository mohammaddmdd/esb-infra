using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetBoxAmount.Models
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
                Result = responseModel.Boxes?.AuthorityBoxVO?
                .Select(item => new ResultData
                {
                    CurrencyName = item.CurrencyName,
                    Amount = item.Amount,
                    Uid = item.Uid
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string CurrencyName { get; set; }

        public string Amount { get; set; }

        public string Uid { get; set; }

    }
}
