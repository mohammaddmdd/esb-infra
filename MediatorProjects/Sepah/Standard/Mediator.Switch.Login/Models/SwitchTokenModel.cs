using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Switch.Login.Models
{
    public class SwitchTokenModel
    {
        public string AccessToken { get; set; }
        public string XSRFTOKEN { get; set; }
        public string RefreshToken { get; set; }
    }
}
