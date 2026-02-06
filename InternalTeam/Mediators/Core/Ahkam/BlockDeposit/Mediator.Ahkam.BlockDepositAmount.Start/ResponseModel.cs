using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ahkam.BlockDepositAmount.Start
{
    public class AhkamError
    {
        public AhkamError()
        {
        }

        public AhkamError(string message, int code)
        {
            ErrorMessage = message;
            ErrorCode = code;
        }

        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

    }

}
