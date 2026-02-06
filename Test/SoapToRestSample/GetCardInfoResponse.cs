using System;
using System.Collections.Generic;
using System.Text;

namespace SoapToRestSample
{
    public class GetCardInfoResponse
    {
        public int RsCode { get; set; }
        public long RefrenceNumber { get; set; }
        public string ResultData { get; set; }
        public string TransDate { get; set; }
        public int SeqNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Message{ get; set; }

    }
}
