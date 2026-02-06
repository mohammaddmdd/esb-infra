using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResultPushMetadata
    {
        public string Title { get; set; }

        public string Image { get; set; }

        public string AppId { get; set; }

        public List<string> Platforms { get; set; }

        public static ResultPushMetadata Create(ResponsePushMetadata data)
        {
            if (data == null)
                return null;

            return new ResultPushMetadata()
            {
                Title = data.Title,
                Image = data.Image,
                AppId = data.AppId,
                Platforms = data.Platforms
            };
        }
    }
}
