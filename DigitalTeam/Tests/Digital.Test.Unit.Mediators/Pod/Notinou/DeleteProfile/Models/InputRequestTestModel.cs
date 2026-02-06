namespace Digital.Test.Unit.Mediators.Pod.Notinou.DeleteProfile.Models
{
    public class InputRequestTest
    {
        /// <summary>
        ///شناسه اصلی پروفایل
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه اصلی پروفایل
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        public bool? Owner { get; set; }

        /// <summary>
        /// شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryIdType { get; set; }
    }
}
