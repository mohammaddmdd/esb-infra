using Simulator.Shared.Enums;

namespace Simulator.Shared.Models.ViewModels
{
    public class AuthenticatedResponse
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }
        public FailureType? FailureType { get; set; }

        public AuthenticatedResult ResultData { get; set; }
        
    }
}
