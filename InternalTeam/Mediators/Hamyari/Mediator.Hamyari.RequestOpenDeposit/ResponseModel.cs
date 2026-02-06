using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Hamyari.RequestOpenDeposit
{
    class SuccessResponseModel
    {
        public string requestVersion { get; set; }
        public string serialNumber { get; set; }
    }

    class ErrorResponseModel
    {
        public int ErrorCode { get; set; }
        public string Message { get; set; }
       
        public ModelStateErrors ModelStateErrors { get; set; }

    }
    public partial class ModelStateErrors
    {
        [JsonProperty("")]
        public string[] message { get; set; }
    }
}
