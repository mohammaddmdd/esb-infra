using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels
{
    public class ResultGuildCode
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public ResultImageInfo ImageInfo { get; set; }

        public bool? Selected { get; set; }


        public static ResultGuildCode Create(ResponseGuildCode data, ILogger logger)
        {
            if (data == null)
                return null;

            return new ResultGuildCode()
            {
                Id = data.Id,
                Code = data.Code,
                Name = data.Name,
                Selected = data.Selected,
                ImageInfo = ResultImageInfo.Create(data.ImageInfo)

            };
        }

    }
}
