using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Ard.DepositGeneralInfo
{
    public class RequestModel
    {
        [Description("شماره سپرده")]
        
        public string depositNumber { get; set; }
    }
}
