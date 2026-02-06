using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.IranianRanking.AvailableInquiries.Models.SubModels
{
    public class AvailableInquiry
    {
        public List<StatusResult> Statuses { get; set; }

        public static AvailableInquiry Create(Response response)
        {
            if (response?.Data is null)
                return null;

            return new AvailableInquiry
            {
                Statuses = response.Data.Statuses != null && response.Data.Statuses.Any() ? response.Data.Statuses.Select(StatusResult.Create).ToList() : null
            };
        }
    }
}
