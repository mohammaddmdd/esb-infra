using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Bi.GeneralWrapper.Models
{
    public class ResponseModel
    {
        public string message { get; set; }
        public string errorMessage { get; set; }
        public List<object> Report { get; set; }
        public bool? IsSuccess { get; set; }
        public int? RsCode { get; set; }
    }
}
