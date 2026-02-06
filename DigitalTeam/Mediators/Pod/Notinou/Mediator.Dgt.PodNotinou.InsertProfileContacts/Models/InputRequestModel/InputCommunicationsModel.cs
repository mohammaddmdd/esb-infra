namespace Mediator.Dgt.PodNotinou.InsertProfileContacts.Models.InputRequestModel
{
    internal class InputCommunications
    {
        /// <summary>
        /// ایمیل
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// شناسه Sso
        /// </summary>
        public long? SsoId { get; set; }

        /// <summary>
        /// شماره موبایل
        /// </summary>
        public string Mobile { get; set; }
    }
}
