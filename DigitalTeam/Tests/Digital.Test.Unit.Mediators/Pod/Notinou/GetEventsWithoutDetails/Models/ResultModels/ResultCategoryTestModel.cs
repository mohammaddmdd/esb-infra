using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetails.Models.ResultModels
{
    public class ResultCategoryTest
    {
        public bool? Active { get; set; }

        public string DisplayName { get; set; }

        public long? Id { get; set; }

        public string InsertTime { get; set; }

        public string Name { get; set; }

        public long? OwnerId { get; set; }

        public string UpdateTime { get; set; }

        public bool? UserDefined { get; set; }

        public static ResultCategoryTest Create(ResponseCategoryTest data)
        {
            if (data == null)
                return null;

            return new ResultCategoryTest()
            {
                Active = data.Active,
                DisplayName = data.DisplayName,
                Id = data.Id,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                Name = data.Name,
                OwnerId = data.OwnerId,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                UserDefined = data.UserDefined,
            };
        }
    }
}
