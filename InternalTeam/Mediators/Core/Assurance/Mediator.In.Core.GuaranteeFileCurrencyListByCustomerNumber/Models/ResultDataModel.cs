using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GuaranteeFileCurrencyListByCustomerNumber.Models
{
    public class ResultData
    {
        public string Code { get; set; }
        public string Title { get; set; }

    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        internal static ResultDataModel Create(GuaranteeTypeCurrencyExternalVOList guarantee)
        {
            if (guarantee == null || guarantee.GuaranteeTypeCurrencyExternalVO == null || !guarantee.GuaranteeTypeCurrencyExternalVO.Any())
            {
                return null;
            }

            return new ResultDataModel()
            {
                Result = guarantee.GuaranteeTypeCurrencyExternalVO?.Select(x => new ResultData()
                {
                    Code = x.Code,
                    Title = x.Title,
                }).ToList()
            };
        }
    }
}


