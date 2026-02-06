namespace Mediator.Dgt.Pod.Podium.ConvertNameToEnglish.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// نام به نوشتار فارسی
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// نام خانوادگی به نوشتار فارسی
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// پیشوند به نوشتار فارسی
        /// </summary>
        public string Prefix { get; set; }

        /// <summary>
        /// پسوند به نوشتار فارسی
        /// </summary>
        public string Postfix { get; set; }
    }
}
