namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels
{
    public class InputContactInfo
    {
        /// <summary>
        /// ایمیل
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// شماره تلفن همراه
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// شناسه Sso  در سامانه احراز هویت
        /// </summary>
        public long? SsoId { get; set; }
    }
}
