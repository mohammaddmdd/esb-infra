using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultBusinessSoft
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public ResultBusinessSoftImageInfo ImageInfo { get; set; }

        public string Image { get; set; }

        public long? NumOfProducts { get; set; }

        public ResultRate Rate { get; set; }

        public string Sheba { get; set; }

        public string Phone { get; set; }

        public string ServiceCallName { get; set; }

        public string SsoId { get; set; }

        public static ResultBusinessSoft Create(ResponseBusinessSoft data)
        {
            if (data == null)
                return null;

            return new ResultBusinessSoft()
            {
                Name = data.Name,
                Id = data.Id,
                Image = data.Image,
                NumOfProducts = data.NumOfProducts,
                Phone = data.Phone,
                Sheba = data.Sheba,
                ServiceCallName = data.ServiceCallName,
                SsoId = data.SsoId,
                ImageInfo = ResultBusinessSoftImageInfo.Create(data.ImageInfo),
                Rate = ResultRate.Create(data.Rate)
            };
        }
    }
}