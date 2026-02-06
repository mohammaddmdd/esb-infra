using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResultModels
{
    public class ResultTemplateTest
    {
        public string Content { get; set; }

        public long? Id { get; set; }

        public string Title { get; set; }

        public bool? Customizable { get; set; }

        public bool? Customized { get; set; }

        public bool? Inherited { get; set; }

        public string TemplateLevel { get; set; }

        public string InsertTime { get; set; }

        public string UpdateTime { get; set; }

        public long? Price { get; set; }

        public static ResultTemplateTest Create(ResponseTemplateTest data)
        {
            if (data == null)
                return null;

            return new ResultTemplateTest()
            {
                TemplateLevel = data.TemplateLevel,
                InsertTime = data.InsertTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                UpdateTime = data.UpdateTimestamp.ConvertMillisecondToDateTimeString(ConstVariables.ResultDateTimeFormat),
                Customizable = data.Customizable,
                Customized = data.Customized,
                Inherited = data.Inherited,
                Content = data.Content,
                Id = data.Id,
                Price = data.Price,
                Title = data.Title
            };
        }
    }
}
