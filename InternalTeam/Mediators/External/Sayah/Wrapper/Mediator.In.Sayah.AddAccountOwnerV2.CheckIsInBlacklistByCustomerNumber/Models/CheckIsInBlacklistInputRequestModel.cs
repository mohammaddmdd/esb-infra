namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckIsInBlacklistByCustomerNumber.Models
{
    public class CheckIsInBlacklistInputRequest
    {
        public string CustomerNumber { get; set; }
        public string NationalCode { get; set; }
        public bool IsReal { get; set; } = true;
    }
}

