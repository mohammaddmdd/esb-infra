using System.Collections.Generic;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Models;
using Mediator.Ex.Cms.Sahand.SendActivationCode.Models.SubModels;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Helpers
{
    public class PropertyMapHelper
    {
        public static Dictionary<string, KeyValuePair<string, object>?> Map(InputRequest inputRequest, DeviceInfoInputRequest deviceInfo)
        {
            if (inputRequest == null || deviceInfo == null)
                return null;

            return new Dictionary<string, KeyValuePair<string, object>?>
            {
                { "Date", new KeyValuePair<string, object>("dataValidUntilTimestamp",inputRequest.DataValidUntilTimestamp) },
                { "DateTime", new KeyValuePair<string, object>("dataValidUntilTimestamp",inputRequest.DataValidUntilTimestamp) },
                { "TransactionId", new KeyValuePair<string, object>("trace",inputRequest.Trace) },
                { "Identifier", new KeyValuePair<string, object>("tokenRequestorId",inputRequest.TokenRequestorId) },
                { "uniqueReference", new KeyValuePair<string, object>("tokenUniqueReference",inputRequest.TokenUniqueReference) },
                { "activationCode", new KeyValuePair<string, object>("encActivationCode",inputRequest.EncActivationCode) },
                { "DeviceName", new KeyValuePair<string, object>("deviceName",deviceInfo.DeviceName) },
                { "SerialNumber", new KeyValuePair<string, object>("serialNumber",deviceInfo.SerialNumber) },
                { "FormFactor", new KeyValuePair<string, object>("formFactor",deviceInfo.FormFactor) },
                { "OSName", new KeyValuePair<string, object>("osName",deviceInfo.OsName) },
                { "OSVersion", new KeyValuePair<string, object>("osVersion",deviceInfo.OsVersion) }
            };
        }
    }
}
