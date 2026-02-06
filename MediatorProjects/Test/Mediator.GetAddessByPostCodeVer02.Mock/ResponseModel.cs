using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.GetAddessByPostCodeVer02.Mock
{
    public class ResponseModel
    {
        public bool? Issuccess { get; set; }
        public int ResCode { get; set; }
        public string ResMsg { get; set; }
        public List<object> Data { get; set; }
    }
}
