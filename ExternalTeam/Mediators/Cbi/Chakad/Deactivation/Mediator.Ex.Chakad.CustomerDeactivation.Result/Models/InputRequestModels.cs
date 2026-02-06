
namespace Mediator.Ex.Chakad.CustomerDeactivation.Result.Models
{
    public class InputRequest
    {
        public int TokenType { get; set; }
        public string CustomerNationalCode { get; set; }
        public string OrganizationNationalCode { get; set; }        
    }
}
