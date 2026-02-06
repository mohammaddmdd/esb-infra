using System.Collections.Generic;

namespace Mediator.Pichak.AcceptCheque.Models
{
    public interface IResponse
    {
    }

    public class FailedResponse : IResponse
    {
        public string errorMessage { get; set; }

        public string errorCode { get; set; }
    }

    public class PichackFailedValidationResponse : IResponse
    {
        public Dictionary<string, string> errorMessage { get; set; }

        public string errorCode { get; set; }
    }
}
