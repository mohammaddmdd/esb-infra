using Mediator.Dgt.Pod.Podium.GetProvinces.Models;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProvinces.Builders.ResultModelBuilder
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
                Result = response.Result?.Select(ResultDataProvince.Create)?.ToList()
            };
        }
    }
}
