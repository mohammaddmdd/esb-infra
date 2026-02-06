
namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models
{
    public class ResultData
    {
        public double? Price { get; set; }

        public long? Status { get; set; }

        public long? TotalCount { get; set; }

        public string TrackerId { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null) return null;
            return new ResultData()
            {
                TotalCount = response.TotalCount,
                Status = response.Status,
                Price = response.Price,
                TrackerId=response.TrackerId
            };
        }
    }
}
