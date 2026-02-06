
namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models
{
    public class ResultData
    {
        public bool? HasError { get; set; }

        public string ErrorCode { get; set; }

        public string Content { get; set; }

        public long? TotalCount { get; set; }

        public long? Status { get; set; }

        public decimal? Price { get; set; }

        public string ErrorDescription { get; set; }

        public string TrackerId { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                HasError = response.HasError,
                ErrorCode = response.ErrorCode,
                Content = response.Content,
                TotalCount = response.TotalCount,
                Status = response.Status,
                Price = response.Price,
                ErrorDescription = response.ErrorDescription,
                TrackerId = response.TrackerId,
            };
        }
    }
}
