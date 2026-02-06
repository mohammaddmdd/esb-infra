namespace Fanap.IPG.Common.Models
{
    public class ClientData
    {
        public string DeviceId { get; set; }
        public string UserAgent { get; set; }
        /// <summary>
        /// ANDROID, IOS, WEB 
        /// </summary>
        public string Platform { get; set; }
    }
}