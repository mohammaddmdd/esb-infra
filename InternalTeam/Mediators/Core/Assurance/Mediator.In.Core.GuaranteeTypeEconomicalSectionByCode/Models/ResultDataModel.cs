using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GuaranteeTypeEconomicalSectionByCode.Models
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
                Result = responseModel.GuaranteeTypeEconomicalSectionExternalVOList?.GuaranteeTypeEconomicalSectionExternalVO?
                .Select(item => new ResultData
                {
                    Id = item.Id,
                    Name = item.Name,
                    Code = item.Code
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }
}