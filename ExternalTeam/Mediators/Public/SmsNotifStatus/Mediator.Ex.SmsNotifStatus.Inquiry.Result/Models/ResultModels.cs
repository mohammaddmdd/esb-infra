
namespace Mediator.Ex.SmsNotifStatus.Inquiry.Result.Models
{
    public class ResultEsbSmsStatusInquiry
    {
        public ResultDataEsb ResultData { get; set; }
    }

    public class ResultDataEsb
    {
        public bool IsActiveSms { get; set; }

        public bool IsActiveNotif { get; set; }
    }
}
