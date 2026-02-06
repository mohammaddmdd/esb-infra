
namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Models.SubModels
{
    public class BodyByte
    {
        public string NationalCode { get; set; }

        public int PersonType { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public int PageSize { get; set; }

        public int PageIndex { get; set; }
    }
}
