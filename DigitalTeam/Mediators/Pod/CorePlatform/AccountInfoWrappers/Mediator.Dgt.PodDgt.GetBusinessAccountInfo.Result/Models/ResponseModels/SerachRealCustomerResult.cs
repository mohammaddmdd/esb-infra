using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models.ResponseModels
{
    public  class SerachRealCustomerResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        public SerachRealCustomerResultData ResultData { get; set; }
    }
}
