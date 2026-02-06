using Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodDgt.GetBusinessAccountInfo.Result.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultAccountInfo AccountInfo { get; set; }

    }
}
