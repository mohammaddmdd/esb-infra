using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.AvailableWithTypeIlcCreditService.Models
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

                Result = response.IlcCreditAvailableWithTypeVO.Select(x => new Result
            {
                Id = x.Id,
                Value = x.Value,
                }).ToList()
            };
        }
    }
    public class Result
    {
        public long Id { get; set; }
        public string Value { get; set; }
    }
}
