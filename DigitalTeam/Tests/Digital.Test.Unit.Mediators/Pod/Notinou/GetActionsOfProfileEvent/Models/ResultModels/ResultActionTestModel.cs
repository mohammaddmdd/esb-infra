using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResultModels
{
    public class ResultActionTest
    {
        public string Name { get; set; }

        public long? Id { get; set; }

        public string Type { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public ResultTemplateTest Template { get; set; }

        public static ResultActionTest Create(ResponseActionTest data)
        {
            if (data == null) return null;

            return new ResultActionTest()
            {
                Template = ResultTemplateTest.Create(data.Template),
                Name = data.Name,
                Id = data.Id,
                Type = data.Type,
                InsertTime = data.InsertTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
                UpdateTime = data.UpdateTimestamp.ToSafeStringDateTimeWithoutDefault(ConstVariables.ResultDateTimeFormat),
            };
        }
    }
}
