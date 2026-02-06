namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.InputRequestModels
{
    public class InputContactInfoTest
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
