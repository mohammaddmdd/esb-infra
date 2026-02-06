namespace SmsNotifStatusContradiction.Models
{
    public class Response
    {
        public bool IsActiveSms { get; set; }
        public bool IsActiveNotif { get; set; }

        public static Response Create(SmsNotifStatus dbResponse)
        {
            if (dbResponse == null)
                return null;
            return new Response
            {
                IsActiveSms = dbResponse.IsActiveSms,
                IsActiveNotif = dbResponse.IsActiveNotif
            };
        }
    }
}
