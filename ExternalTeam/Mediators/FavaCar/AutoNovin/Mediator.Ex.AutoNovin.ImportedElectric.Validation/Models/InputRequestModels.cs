namespace Mediators.AutoNovin.Save.Models
{
    public class InputRequest
    {
        public string NationalCode { get; set; }

        public string Grade { get; set; }

        public string DateTime { get; set; }

        public int Status { get; set; } = 1;
    }
}
