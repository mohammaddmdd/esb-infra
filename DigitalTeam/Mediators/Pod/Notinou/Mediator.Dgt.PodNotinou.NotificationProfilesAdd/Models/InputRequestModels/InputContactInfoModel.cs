namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels
{
    public class InputContactInfo
    {
        public string Email { get; set; }

        public string Mobile { get; set; }

        /// <summary>
        /// شناسه Sso  در سامانه احراز هویت
        /// </summary>
        public long? SsoId { get; set; }
    }
}
