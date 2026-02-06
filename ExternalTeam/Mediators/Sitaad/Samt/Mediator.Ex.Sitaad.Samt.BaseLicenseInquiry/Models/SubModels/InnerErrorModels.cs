
namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    public class InnerError
    {
        public string error_code { get; set; }
        public string message { get; set; }
        public int data_count { get; set; }
        public object[] data { get; set; }
    }

}
