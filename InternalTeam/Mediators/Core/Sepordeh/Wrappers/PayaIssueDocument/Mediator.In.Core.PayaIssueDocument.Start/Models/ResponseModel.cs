using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.Core.PayaIssueDocument.Start.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public GetBillStructureResult ResultData { get; set; }
    }
    public class GetBillStructureResult
    {
        public string TransferMoneyBillStructure { get; set; }
    }
}