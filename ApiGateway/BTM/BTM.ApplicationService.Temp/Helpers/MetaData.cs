using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Sso;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTM.ApplicationService.Temp.Helpers
{
    public class MetaData
    {
        public string CoreUserName { get; set; }
        public string CorePassword { get; set; }
        private string _AccessToken;
        public string AccessToken
        {
            get
            {
                //try
                //{
                //    if (string.IsNullOrWhiteSpace(_AccessToken))
                //        return _AccessToken;

                //    if (StaticSsoHandler.IsExpired(_AccessToken))
                //    {
                //        var newToken = StaticSsoHandler.GenerateNewTokenByOldToken(_AccessToken).Result;
                //        _AccessToken = newToken.AccessToken;
                //    }
                //}
                //catch (Exception ex)
                //{
                //    StaticLogger.Logger.Error(ex, "Problem in refreshToken");
                //}
                return _AccessToken;
            }
            set
            {
                _AccessToken = value;
            }
        }
        public string CoreClient { get; set; }
        public string BranchCode { get; set; }
    }
}
