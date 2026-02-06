using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultTagTreeSoft
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        internal static List<ResultTagTreeSoft> Create(List<ResponseTagTreeSoftSrv> data)
        {
            if (data == null)
                return null;

            var results = data.Select(s => new ResultTagTreeSoft
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
            }).ToList();
            return results;
        }
    }
}
