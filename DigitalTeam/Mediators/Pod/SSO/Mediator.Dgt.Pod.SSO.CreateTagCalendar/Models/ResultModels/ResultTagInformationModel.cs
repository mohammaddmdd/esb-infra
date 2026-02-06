using Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models.ResultModels
{
    internal class ResultTagInformation
    {
        public long? TagId { get; set; }

        public string TagName { get; set; }

        public string Color { get; set; }

        public string CreatorUser { get; set; }

        public string TagCode { get; set; }

        public static ResultTagInformation Create(ResponseResult data)
        {
            if (data == null)
                return null;

            return new ResultTagInformation()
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
