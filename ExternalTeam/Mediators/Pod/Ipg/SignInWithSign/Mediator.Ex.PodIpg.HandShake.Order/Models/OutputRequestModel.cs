
namespace Mediator.Ex.PodIpg.HandShake.Order.Models
{
    internal class OutputRequest
    {
        public string DeviceUid { get; set; }

        public string DeviceName { get; set; }

        public string DeviceOs { get; set; }

        public string DeviceAppVersion { get; set; }

        public string DeviceOsVersion { get; set; }

        public string DeviceType { get; set; }

        public string DeviceLat { get; set; }

        public string DeviceLon { get; set; }

        public string DeviceAppName { get; set; }

        public string DeviceClientIp { get; set; }

        public string Algorithm { get; set; }

        public string ClientId { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string deviceUid, string clientId)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Algorithm = inputRequest.Algorithm,
                DeviceAppName = inputRequest.DeviceAppName,
                DeviceAppVersion = inputRequest.DeviceAppVersion,
                DeviceClientIp = inputRequest.DeviceClientIp,
                DeviceLat = inputRequest.DeviceLat,
                DeviceLon = inputRequest.DeviceLon,
                DeviceName = inputRequest.DeviceName,
                DeviceOs = inputRequest.DeviceOs,
                DeviceOsVersion = inputRequest.DeviceOsVersion,
                DeviceType = inputRequest.DeviceType,
                ClientId = clientId,
                DeviceUid = deviceUid
            };
        }
    }
}
