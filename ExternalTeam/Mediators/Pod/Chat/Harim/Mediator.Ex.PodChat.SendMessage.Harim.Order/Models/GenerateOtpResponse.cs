using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodChat.SendMessage.Harim.Order.Models
{
    public class GenerateOtpResponse
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }
        public string MobileNumber { get; set; }
        public string OtpTimeout { get; set; }
        public string Otp { get; set; }
    }
}
