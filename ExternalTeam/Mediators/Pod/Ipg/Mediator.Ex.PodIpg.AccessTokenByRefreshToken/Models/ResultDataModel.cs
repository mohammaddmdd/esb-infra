using System;

namespace Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Models
{
    public class ResultData
    {
        /// <summary>
        /// توکن دسترسی
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        /// 	شناسه دستگاه کاربر
        /// </summary>
        public string DeviceUid { get; set; }
        /// <summary>
        /// زمان انقضا
        /// </summary>
        public long? ExpiresIn { get; set; }
        /// <summary>
        /// شناسه توکن
        /// </summary>
        public string IdToken { get; set; }
        /// <summary>
        /// بروزرسانی توکن
        /// </summary>
        public string RefreshToken { get; set; }
        /// <summary>
        /// محدوده
        /// </summary>
        public string Scope { get; set; }
        /// <summary>
        /// نوع توکن
        /// </summary>
        public string TokenType { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                AccessToken = response.AccessToken,
                DeviceUid = response.DeviceUid,
                ExpiresIn = response.ExpiresIn,
                IdToken = response.IdToken,
                RefreshToken = response.RefreshToken,
                Scope = response.Scope,
                TokenType = response.TokenType
            };
        }
    }
}
