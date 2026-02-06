using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }

        public static OutputRequest Create(string ownerNationalCode)
        {
            return new OutputRequest
            {
                NationalCode = ownerNationalCode,
            };
        }
    }

}
