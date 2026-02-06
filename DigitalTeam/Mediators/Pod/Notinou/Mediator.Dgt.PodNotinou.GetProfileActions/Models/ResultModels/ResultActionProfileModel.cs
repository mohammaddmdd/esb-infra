using Mediator.Dgt.PodNotinou.GetProfileActions.Helpers;
using Mediator.Dgt.PodNotinou.GetProfileActions.Models.ResponseModels;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.GetProfileActions.Models.ResultModels
{
    public class ResultActionProfile
    {
        public string ActionType { get; set; }

        public long? Id { get; set; }

        public string Name { get; set; }

        public string PersianType { get; set; }

        public string InsertTimestamp { get; set; }

        public string UpdateTimestamp { get; set; }

        public static List<ResultActionProfile> Create(List<ActionTypeItemResponse> data, ILogger logger)
        {
            if (data == null) return null;

            var results = data.Select(s => new ResultActionProfile
            {
                ActionType = s.ActionType,
                Id = s.Id,
                Name = s.Name,
                PersianType = s.PersianType,
                InsertTimestamp = s.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(logger),
                UpdateTimestamp = s.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(logger)
            }).ToList();

            return results;
        }
    }
}
