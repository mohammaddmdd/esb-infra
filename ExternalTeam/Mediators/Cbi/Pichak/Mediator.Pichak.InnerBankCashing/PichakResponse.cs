using System.Collections.Generic;

namespace Mediator.Pichak.InnerBankCashing
{
    public class PichakResponse
    {
        public bool resultCashing { get; set; }
        public List<Conflict> conflictList { get; set; }
    }

    public class Conflict
    {
        public string errorCode { get; set; }
        public string errorMessage { get; set; }
    }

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
