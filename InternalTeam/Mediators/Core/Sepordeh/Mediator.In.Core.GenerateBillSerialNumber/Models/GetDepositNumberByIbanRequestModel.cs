namespace Mediator.In.Core.GenerateBillSerialNumber.Models
{
    public class GetDepositNumberByIbanRequestModel
    {
        public string IbanNumber { get; set; }
        public decimal Amount { get; set; }
        public string BillNumber { get; set; }
    }
}