using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.LoadCitiesInIlcCreditService.Models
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

                Result = response.IlcCreditCityVO.Select(x => new Result
                {
                    CityId = x.CityId,
                    Name = x.Name,
        }).ToList()
            };
        }
    }
    public class Result
    {
        public long CityId { get; set; }
        public string Name { get; set; }
    }
}
