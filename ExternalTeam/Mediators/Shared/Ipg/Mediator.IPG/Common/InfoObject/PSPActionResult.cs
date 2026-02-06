using System;
using System.Collections.Generic;

namespace Fanap.IPG.Common.InfoObject
{
    public class PspActionResult<T>
    {
        public Boolean IsSuccess{ get; set; }
        public string Message{ get; set; }
        public List<T> ResultList{ get; set; }        
        public T ResultData { get; set; }
        public int ResultCode{ get; set; }
    }
}
