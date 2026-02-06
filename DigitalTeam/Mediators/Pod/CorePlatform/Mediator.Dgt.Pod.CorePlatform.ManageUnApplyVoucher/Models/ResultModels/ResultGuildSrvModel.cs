using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResultModels
{
    public class ResultGuildSrv
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public static ResultGuildSrv Create(ResponseGuildSrv data)
        {
            if (data == null)
                return null;

            return new ResultGuildSrv()
            {
                Id = data.Id,
                Name = data.Name,
                Code = data.Code,
            };
        }

    }
}
