using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.ExceptionHandler.V11.Models
{
    public class AhkamError
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        public static AhkamError Set(int code, string message)
        {
            return new AhkamError()
            {
                ErrorCode = code,
                ErrorMessage = message
            };
        }
    }
}
