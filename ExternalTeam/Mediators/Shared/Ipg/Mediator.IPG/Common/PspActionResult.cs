using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Fanap.IPG.Common
{
    public class PspActionResult<T>
    {
        public Boolean IsSuccess { get; set; }
        public string Message { get; set; }
        public  T ResultData{ get; set; }
        public  List<T> ResultList{ get; set; }
        
    }
}
        
       