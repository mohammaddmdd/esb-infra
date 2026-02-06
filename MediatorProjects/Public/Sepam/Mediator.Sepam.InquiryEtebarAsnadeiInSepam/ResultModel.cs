using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Sepam.InquiryEtebarAsnadeiInSepam
{
    class ResultModel
    {
        public bool IsSuceess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }
    class ResultData
    {
        public string TrackingCode { get; set; }
        public string EtebarAsnadeiCode { get; set; }
        public string NationalId { get; set; }
        public string EtebarAsnadeiInfo { get; set; }
        public int Status { get; set; }
    }
}
