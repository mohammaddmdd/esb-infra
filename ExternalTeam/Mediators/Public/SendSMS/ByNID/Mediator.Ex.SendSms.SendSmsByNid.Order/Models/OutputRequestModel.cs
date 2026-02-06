namespace Mediator.Ex.SendSms.SendSmsByNid.Order.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }
        public static OutputRequest Set(string nationalId)
        {
            if (string.IsNullOrWhiteSpace(nationalId)) return null;
            return new OutputRequest { NationalCode = nationalId };
        }
    }

}
