using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models
{
    public class InputRequest
    {
        /// <summary>
        /// آرایه ای شامل اطلاعات مورد نیاز ایجاد پروفایل کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputUserProfileRequest> UserProfileRequest { get; set; }

        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public long? UserId { get; set; }

        public bool UserProfileHasExceedMaxItem(int maxSize)
        {
            bool isValid = true;

            if (UserProfileRequest?.Count <= maxSize)
                isValid = false;

            return isValid;
        }

        public bool UserProfileHasAnyItem()
        {
            return UserProfileRequest.Any();
        }
    }
}
