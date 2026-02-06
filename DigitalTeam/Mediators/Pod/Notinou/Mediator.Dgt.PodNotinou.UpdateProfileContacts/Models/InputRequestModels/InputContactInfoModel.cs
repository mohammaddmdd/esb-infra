namespace Mediator.Dgt.PodNotinou.UpdateProfileContacts.Models.InputRequestModels
{
    internal class InputContactInfo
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
