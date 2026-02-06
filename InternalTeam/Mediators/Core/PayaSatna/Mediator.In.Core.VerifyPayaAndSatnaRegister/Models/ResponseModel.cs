using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.VerifyPayaAndSatnaRegister.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        
        public int RsCode { get; set; }
        
        public string Message { get; set; }
    }
}
