namespace Digital.Test.Unit.Mediators.Pod.Podium.ConvertNameToEnglish.Models
{
    public class InputRequestTest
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
