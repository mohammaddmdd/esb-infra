using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProvincesCities.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccessful(Response response)
        {
            return new ResultData
            {
                Count = response.Count,
                ReferenceNumber = response.ReferenceNumber,
                Ott = response.Ott,
                Result = Create(response.Result)
            };
        }

        private static List<ResultCity> Create(List<ResponseResult> data)
        {
            if (data == null)
                return null;
            return data.Select(s => new ResultCity
            {
                StateId = s.StateId,
                StateName = s.StateName,
                Id = s.Id,
                Name = s.Name,
            }).ToList();

        }

    }
}
