using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResultModels
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultCity> Result { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                Count = data.Count,
                Ott = data.Ott,
                ReferenceNumber = data.ReferenceNumber,
                Result = data.Result?.Select(ResultCity.Create)?.ToList()
            };
        }
    }
}
