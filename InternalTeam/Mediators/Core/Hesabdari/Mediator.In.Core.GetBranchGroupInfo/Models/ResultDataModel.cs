using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetBranchGroupInfo.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.ServiceVOList?.BranchVO?.Select(x => new ResultData
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name,
                    SamCode = x.SamCode,
                    SwiftCode = x.SwiftCode
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string SwiftCode { get; set; }
        public string SamCode { get; set; }

    }
}
