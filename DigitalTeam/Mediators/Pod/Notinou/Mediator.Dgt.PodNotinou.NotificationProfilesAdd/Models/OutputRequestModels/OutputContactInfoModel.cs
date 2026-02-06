using Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputContactInfo
    {
        /// <summary>
        /// درصورتیکه ایمیل وارد نشود و برای ssoId وارد شده یا پیدا شده توسط شماره همراه فرد، بتوان به ایمیل دست پیدا کرد ، از آن مقدار برای ایمیل استفاده خواهد شد
        /// </summary>
        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        [JsonProperty("mobile", NullValueHandling = NullValueHandling.Ignore)]
        public string Mobile { get; set; }

        /// <summary>
        ///وارد کردن شماره تماس یا SsoId که از روی آن بتوان به اطلاعات تماس دست یافت اجباری است
        /// </summary>
        [JsonProperty("ssoId", NullValueHandling = NullValueHandling.Ignore)]
        public long? SsoId { get; set; }

        public static OutputContactInfo Create(InputContactInfo data)
        {
            if (data == null)
                return null;

            return new OutputContactInfo
            {
                Email = data.Email,
                Mobile = data.Mobile,
                SsoId = data.SsoId
            };
        }
    }
}
