using Simulator.Shared.Enums;

namespace Simulator.Shared.Models.ViewModels
{
    public class AuthenticatedResult
    {
        public string Token { get; set; }
        public Role Role { get; set; }
    }
}