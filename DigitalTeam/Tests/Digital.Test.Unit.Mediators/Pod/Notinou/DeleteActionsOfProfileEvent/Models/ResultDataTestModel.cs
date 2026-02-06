namespace Digital.Test.Unit.Mediators.Pod.Notinou.DeleteActionsOfProfileEvent.Models
{
    internal class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount
            };
        }
    }
}
