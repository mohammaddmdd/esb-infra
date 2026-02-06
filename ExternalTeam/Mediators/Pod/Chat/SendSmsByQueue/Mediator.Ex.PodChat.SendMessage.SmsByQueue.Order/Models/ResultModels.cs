
namespace Mediator.Ex.PodChat.SendMessage.SmsByQueue.Order
{
    public class ResultEsbNotifStatusInquiry
    {       
        public ResultDataEsb ResultData { get; set; }
    }

    public class ResultDataEsb
    {
        public bool IsActiveSms { get; set; }

        public bool IsActiveNotif { get; set; }
    }
}
