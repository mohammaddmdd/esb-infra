using System.Collections.Generic;

namespace Mediator.Pichak.CancelCheque.Models
{
    public interface IResponse
    {
    }

    public class FailedResponse : IResponse
    {
        public string errorMessage { get; set; }

        public string errorCode { get; set; }
    }

    public class FailedValidationResponse : IResponse
    {
        public Dictionary<string, string> errorMessage { get; set; }

        public string errorCode { get; set; }
    }
}
