using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.RefrencesIlcCreditService.Models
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

                Result = response.IlcCreditRefrencesVO.Select(x => new Result
            {
                GroupNumber = x.GroupNumber,
                Name = x.Name,
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string GroupNumber { get; set; }
        public string Name { get; set; }
    }
}



