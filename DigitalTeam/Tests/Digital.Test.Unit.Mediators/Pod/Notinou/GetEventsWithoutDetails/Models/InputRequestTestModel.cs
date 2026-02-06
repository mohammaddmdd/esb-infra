namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models
{
    public class InputRequestTest
    {
        public bool? Owner { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public int? Offset { get; set; }

        public int? Size { get; set; }

        public string EventName { get; set; }

        public string EventCategoryName { get; set; }

        public bool? BusinessActivation { get; set; }

        public bool? WithContactInfo { get; set; }
    }
}
