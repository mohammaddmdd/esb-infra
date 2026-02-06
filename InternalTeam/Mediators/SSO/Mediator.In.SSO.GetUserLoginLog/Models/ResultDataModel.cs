using Mediator.In.SSO.GetUserLoginLog.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.SSO.GetUserLoginLog.Models
{
    public class ResultDataModel
    {
        public List<LoginLogInfo> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || !response.LoginLogs.Any())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.LoginLogs.Select(x =>
                 new LoginLogInfo
                 {
                     Address = x.Address,
                     State = x.State,
                     Time = x.Time.ToSafeLong().UnixTimeStampToDateTime()
                 }).ToList()
            };
        }
    }

    public class LoginLogInfo
    {

        public string Address { get; set; }
        public string State { get; set; }
        public string Time { get; set; }
    }

}
