using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Siagh.Proxy.Models
{
    public class Result
    {
        public int ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public static Result Create(int errorCode, string errorMessage)
        {
            return new Result { ErrorCode = errorCode, ErrorMessage = errorMessage };
        }
    }
}
