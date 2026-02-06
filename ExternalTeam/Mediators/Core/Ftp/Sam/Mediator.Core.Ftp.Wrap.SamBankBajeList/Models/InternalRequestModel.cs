using System.Collections.Generic;

namespace Mediator.Core.Ftp.SamBankBajeList.Models
{
    public class InternalRequest 
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public object ResultData { get; set; }
    }
}
