
namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnly.Models
{
    public interface IRequestBody { }
    public class InputRequest : IRequestBody
    {
        public string IDNo { get; set; }
    }
}
