using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.ChequeUnblock
{
    public interface IResponse
    {
    }

    public class PichackFailedResponseModel : IResponse
    {
        public string errorMessage { get; set; }
        public string errorCode { get; set; }
    }

    public class PichackFailedValidationResponseModel : IResponse
    {
        public Dictionary<string, string> errorMessage { get; set; }
        public string errorCode { get; set; }
    }
}
