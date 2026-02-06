namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckPersonIncapabilityByNationalCode.Models
{
    public class InputRequestModel
    {
        public Customer Customer { get; set; }
    }
    public class Customer
    {
        public string NationalCd { get; set; }
        public string LegalId { get; set; }

    }
}
