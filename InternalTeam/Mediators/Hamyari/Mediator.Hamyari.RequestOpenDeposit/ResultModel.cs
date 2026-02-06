using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Hamyari.RequestOpenDeposit
{
    class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }

    }
    class ResultData
    {
        public string RequestVersion { get; set; }
        public string SerialNumber { get; set; }

    }
}
