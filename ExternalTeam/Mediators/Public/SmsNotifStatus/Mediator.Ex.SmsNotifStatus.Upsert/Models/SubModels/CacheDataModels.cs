
namespace Mediator.Ex.SmsNotifStatus.Upsert.Models.SubModels
{
    public class CacheData
    {
        public bool IsActiveSms { get; set; }

        public bool IsActiveNotif { get; set; }

        public static CacheData Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new CacheData()
            {
                IsActiveNotif = inputRequest.IsActiveNotif,
                IsActiveSms = inputRequest.IsActiveSms
            };
        }
    }
}
