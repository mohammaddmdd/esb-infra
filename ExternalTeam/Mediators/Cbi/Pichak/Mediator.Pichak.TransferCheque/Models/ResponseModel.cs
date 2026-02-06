using System.Collections.Generic;

namespace Mediator.Pichak.TransferCheque.Models
{
    public class Response
    {
        public int resultCode { get; set; }
    }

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
