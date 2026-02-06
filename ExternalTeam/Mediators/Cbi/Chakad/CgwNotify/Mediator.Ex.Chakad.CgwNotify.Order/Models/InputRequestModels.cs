
namespace Mediator.Ex.Chakad.CgwNotify.Order.Models
{
    public interface IInputRequest { }
    public class InputRequest : IInputRequest
    {
        public string NationalCode { get; set; }

        public string SayadNumber { get; set; }

        public string Message { get; set; }

        public int? RsCode { get; set; }
    }
}
