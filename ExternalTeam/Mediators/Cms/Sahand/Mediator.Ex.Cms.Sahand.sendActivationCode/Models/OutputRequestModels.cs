using Mediator.Ex.Cms.Sahand.SendActivationCode.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Models
{
    public class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest, DeviceInfoInputRequest deviceInfo, ActivationMethodInputRequest activation, string serviceName, string username, string password)
        {
            if (inputRequest == null || deviceInfo == null || activation == null)
                return null;

            return new Dictionary<string, string>
            {
                {"serviceName",serviceName },
                {"userName",username },
                {"password", password},
                {"trace", inputRequest.Trace},
                {"identifier", inputRequest.TokenRequestorId },
                {"uniqueReference", inputRequest.TokenUniqueReference},
                {"deviceName", deviceInfo.DeviceName},
                {"serialNumber",deviceInfo.SerialNumber},
                {"formFactor", deviceInfo.FormFactor},
                {"osName", deviceInfo.OsName},
                {"osVersion", deviceInfo.OsVersion},
                {"type", activation.Type},
                {"value", activation.Value},
                {"activationCode", inputRequest.EncActivationCode},
                {"expireDate", inputRequest.DataValidUntilTimestamp},
            };
        }

    }
}
