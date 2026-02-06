using System.Collections.Generic;

namespace Mediator.Core.GetCustomerSignature
{
    public class ResultModel
    {
        public int Rscode { get; set; }

        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string CustomerNumber { get; set; }
        public List<ResultData> ResultData { get; set; }
    }

    public class ResultData
    {
        public string Image { get; set; }
        public string SignatureId { get; set; }
        public string Description { get; set; }

    }
}
