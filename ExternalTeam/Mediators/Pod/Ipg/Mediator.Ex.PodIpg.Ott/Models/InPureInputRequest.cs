using Mediator.Ex.PodIpg.Ott.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Ex.PodIpg.Ott.Models
{
    /// <summary>
    /// This inpure class will use config to set it's token be cautious
    /// </summary>
    public class InPureInputRequest : IInputRequest
    {
        [Description("توکن")]
        public string Token { get; set; }
    }
}
