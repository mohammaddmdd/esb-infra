using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GuaranteeFileCashDepositCurrencyListByCustomerNumber.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null ||
                responseModel.GuaranteeTypeCurrencyExternalVOList == null ||
                responseModel.GuaranteeTypeCurrencyExternalVOList.GuaranteeTypeCurrencyExternalVO == null ||
                !responseModel.GuaranteeTypeCurrencyExternalVOList.GuaranteeTypeCurrencyExternalVO.Any())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.GuaranteeTypeCurrencyExternalVOList.GuaranteeTypeCurrencyExternalVO
                .Select(item => new ResultData
                {
                    Code = item.Code,
                    Title = item.Title
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string Code { get; set; }

        public string Title { get; set; }
    }
}