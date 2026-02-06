using Mediator.Ex.PodIpg.HandShake.Helpers;

namespace Mediator.Ex.PodIpg.HandShake.Models
{
    public static class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var outputParams = new List<KeyValuePair<string, string>>();
            outputParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("device_uid", inputRequest.DeviceUid)
            });

            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_name", inputRequest.DeviceName);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_os", inputRequest.DeviceOs);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_app_version", inputRequest.DeviceAppVersion);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_os_version", inputRequest.DeviceOsVersion);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_type", inputRequest.DeviceType);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_lat", inputRequest.DeviceLat);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_lon", inputRequest.DeviceLon);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_app_name", inputRequest.DeviceAppName);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "device_client_ip", inputRequest.DeviceClientIp);
            CommonHelper.AddOnNotNullOrWhiteSpace(outputParams, "algorithm", inputRequest.Algorithm);

            return outputParams;
        }
    }
}