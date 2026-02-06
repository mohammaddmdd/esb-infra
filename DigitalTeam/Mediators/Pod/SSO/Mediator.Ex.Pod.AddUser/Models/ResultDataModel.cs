using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.AddUser.Models
{
    public class ResultData
    {
        public string AccessToken { get; set; }
        public string DeviceUid { get; set; }
        public long? ExpiresIn { get; set; }
        public string IdToken { get; set; }
        public string Scope { get; set; }
        public string TokenType { get; set; }
        public string SsoId { get; set; }

        internal static ResultData Create(Response response,string ssoId)
        {
            if (response == null) return null;
            return new ResultData
            {
                AccessToken = response.AccessToken,
                DeviceUid = response.DeviceUid,
                ExpiresIn = response.ExpiresIn,
                IdToken = response.IdToken,
                Scope = response.Scope,
                TokenType = response.TokenType,
                SsoId = ssoId
            };
        }
    }
}
