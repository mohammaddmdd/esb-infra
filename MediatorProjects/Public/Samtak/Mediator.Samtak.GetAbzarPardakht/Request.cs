using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.GetAbzarPardakht
{
    public class Request
    {
        public string BankShobehCode { get; set; }
        public string ShomarehAbzar { get; set; }
    }

}
