
namespace Mediator.Ex.Chakad.ChequeIssue.Models
{
    public interface ICustomer
    {
        string ShahabId { get; set; }

        string IdCode { get; set; }

        int IdType { get; set; }

        string Name { get; set; }
    }
}
