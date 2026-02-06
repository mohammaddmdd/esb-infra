namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileContacts.Models.InputRequestModels
{
    internal class InputContactInfoTest
    {
        /// <summary>
        /// ایمیل
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// شناسه کاربر در sso پاد
        /// </summary>
        public long? SsoId { get; set; }

        /// <summary>
        /// شماره تلفن همراه
        /// </summary>
        public string Mobile { get; set; }
    }
}
