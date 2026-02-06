using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Core.IssueDocument.Models
{
    internal class BillStructureResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BillStructureResult ResultData { get; set; }
    }

    public class BillStructureResult
    {
        public string TransferMoneyBillStructure { get; set; }
    }
}
