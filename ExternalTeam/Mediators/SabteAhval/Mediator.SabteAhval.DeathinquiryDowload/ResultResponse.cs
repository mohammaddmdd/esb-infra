using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabteAhval.DeathinquiryDownload
{
    class ResultResponse
    {

        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool Issucces { get; set; }

        public DataModel ResultData { get; set; }
    }


    public class DataModel
    {
        public string Data { get; set; }
        public string Filename { get; set; }
        public int Index { get; set; }
    }

}
