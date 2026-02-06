using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.Pod.Podium.GetProvinces.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResultDataProvince> Result { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Result = response.Result?.Select(ResultDataProvince.Create)?.ToList()
            };
        }
    }
}
