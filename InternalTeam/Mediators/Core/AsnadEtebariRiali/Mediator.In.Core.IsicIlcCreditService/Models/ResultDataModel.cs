using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.IsicIlcCreditService.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel()
            {
                Result = response.IlcCreditIsicVO.Select(x => new Result
            {
                Code = x.Code,
                Name = x.Name
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
