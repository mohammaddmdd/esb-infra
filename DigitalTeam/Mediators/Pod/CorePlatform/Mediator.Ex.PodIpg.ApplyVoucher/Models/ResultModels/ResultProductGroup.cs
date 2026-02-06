using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultProductGroup
    {
        public long? Id { get; set; }

        public List<string> SharedAttributeCodes { get; set; }

        internal static ResultProductGroup Create(ResponseProductGroupSrv data)
        {
            if (data == null)
                return null;
            return new ResultProductGroup()
            {
                Id = data.Id,
                SharedAttributeCodes = data.SharedAttributeCodes,
            };
        }
    }
}
