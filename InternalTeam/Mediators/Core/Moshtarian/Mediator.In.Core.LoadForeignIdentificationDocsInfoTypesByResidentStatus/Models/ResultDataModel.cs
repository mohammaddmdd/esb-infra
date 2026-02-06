using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.LoadForeignIdentificationDocsInfoTypesByResidentStatus.Models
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
                Result = responseModel.CustomerBasicInfoVOList?.CustomerBasicInfoVO?
                .Select(item => new ResultData
                {
                    Id = item.Id,
                    Name = item.Name
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}