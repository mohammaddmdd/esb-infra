using System.ComponentModel;

namespace Mediator.Ex.PodIpg.SendOtp.Models.Results
{

    public class ResultData
    {
        [Description("طول کد")]
        public long? CodeLength { get; set; }

        [Description("انقضا")]
        public long? ExpiresIn { get; set; }

        [Description("شناسه")]
        public string Identity { get; set; }

        [Description("ارسال قبل")]
        public bool? SentBefore { get; set; }

        [Description("نوع")]
        public string Type { get; set; }

        [Description("شناسه کاربر")]
        public long? UserId { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response == null) return null;

            return new ResultData
            {
                CodeLength = response?.CodeLength,
                ExpiresIn = response?.ExpiresIn,
                Identity = response?.Identity,
                SentBefore = response?.SentBefore,
                Type = response.Type,
                UserId = response?.UserId
            };
        }
    }
}
