using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.AssuranceTypeIlcCreditService.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }

        public static ResultDataModel Create(List response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel()
            {
                Result = response.IlcCreditAssuranceTypeVO.Select(x => new Result
            {
                Code = x.Code,
                Name = x.Name,
                AssuranceId = x.AssuranceId
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public long AssuranceId { get; set; }
    }
}
