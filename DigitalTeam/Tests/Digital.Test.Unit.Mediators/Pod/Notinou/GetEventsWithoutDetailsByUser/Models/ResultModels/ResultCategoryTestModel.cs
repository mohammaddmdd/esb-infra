using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models.ResultModels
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
                Name = data.Name,
                OwnerId = data.OwnerId,
                UserDefined = data.UserDefined,
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat)
            };
        }
    }
}