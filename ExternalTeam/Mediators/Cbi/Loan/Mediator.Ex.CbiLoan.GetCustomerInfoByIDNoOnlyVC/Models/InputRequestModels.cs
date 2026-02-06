
namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoOnlyVC.Models
{
    public interface IRequestBody { }
    public class InputRequest : IRequestBody
    {
        public string PIDNO { get; set; }

       /* public string CIDNo { get; set; }

        public string TraceCD { get; set; }*/
    }
}
