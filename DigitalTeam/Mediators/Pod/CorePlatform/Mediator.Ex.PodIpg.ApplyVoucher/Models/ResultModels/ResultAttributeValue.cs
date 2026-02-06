using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultAttributeValue
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Value { get; set; }

        internal static List<ResultAttributeValue> Create(List<ResponseAttributeValueSrv> data)
        {
            if (data == null) return null;

            var results = data.Select(s => new ResultAttributeValue
            {
                Code = s.Code,
                Name = s.Name,
                Value = s.Value

            }).ToList();
            return results;
        }
    }
}
