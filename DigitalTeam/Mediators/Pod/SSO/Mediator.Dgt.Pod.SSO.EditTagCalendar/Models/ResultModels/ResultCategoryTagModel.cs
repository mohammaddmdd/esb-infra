using Mediator.Dgt.Pod.SSO.EditTagCalendar.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.EditTagCalendar.Models.ResultModels
{
    internal class ResultCategoryTag
    {
        public long? TagId { get; set; }

        public string TagName { get; set; }

        public string Color { get; set; }

        public string CreatorUser { get; set; }

        public string TagCode { get; set; }

        public static ResultCategoryTag Create(ResponseCategoryTag data)
        {
            if (data == null)
                return null;

            return new ResultCategoryTag()
            {
                TagId = data.Id,
                TagName = data.TagName,
                Color = data.Color,
                TagCode = data.TagCode,
                CreatorUser = data.CreatorUser
            };
        }
    }
}