namespace Mediator.Ex.SmsNotifStatus.Inquiry.Models.SubModels
{
    public class ResultData
    {
        public bool? IsActiveSms { get; set; }
        public bool? IsActiveNotif { get; set; }
        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;
            return new ResultData
            {
                IsActiveNotif = response.IsActiveNotif,
                IsActiveSms = response.IsActiveSms,
            };
        }
    }
}
