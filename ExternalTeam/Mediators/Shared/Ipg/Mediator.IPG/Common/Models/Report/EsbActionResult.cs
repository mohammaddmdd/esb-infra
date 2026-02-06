using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.Report
{
    public class EsbActionResult<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public T ResultData { get; set; }

        public EsbActionResult()
        {
                

        }
    }
    
}
