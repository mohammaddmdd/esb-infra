using System.Collections.Generic;


namespace Mediator.In.Edgham.Ghavamin.InstallmentPayment.Models
{
    public class ResponseModel
    {
        public string UID { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

    }
}
