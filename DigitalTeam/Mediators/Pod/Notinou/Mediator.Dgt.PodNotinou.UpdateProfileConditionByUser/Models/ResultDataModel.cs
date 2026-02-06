namespace Mediator.Dgt.PodNotinou.UpdateProfileConditionByUser.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceId,
                TotalCount = response.TotalCount
            };
        }
    }
}
