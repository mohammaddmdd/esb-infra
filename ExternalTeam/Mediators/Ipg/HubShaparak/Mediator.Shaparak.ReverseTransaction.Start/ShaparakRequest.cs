using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Shaparak.ReverseTransaction.Start
{
    public class Request
    {
        public string TrackingNumber { get; set; }

        public string RegistrationDate { get; set; }

        public string Amount { get; set; }

    }
}
