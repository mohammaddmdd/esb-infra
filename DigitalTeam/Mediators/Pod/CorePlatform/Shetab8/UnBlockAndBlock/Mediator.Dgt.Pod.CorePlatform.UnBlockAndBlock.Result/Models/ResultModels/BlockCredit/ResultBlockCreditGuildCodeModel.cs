using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResultModels.BlockCredit
{
    public class ResultBlockCreditGuildCode
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public ResultBlockCreditImageInfo ImageInfo { get; set; }

        public bool? Selected { get; set; }

        public static ResultBlockCreditGuildCode Create(ResponseBlockCreditGuildCode response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultBlockCreditGuildCode
            {
                Id = response.Id,
                Name = response.Name,
                Code = response.Code,
                ImageInfo = ResultBlockCreditImageInfo.Create(response.ImageInfo),
                Selected = response.Selected,
            };
        }
    }
}
