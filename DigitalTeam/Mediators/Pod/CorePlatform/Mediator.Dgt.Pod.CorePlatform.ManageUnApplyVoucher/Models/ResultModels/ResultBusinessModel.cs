using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResultModels
{
    public class ResultBusiness
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Image { get; set; }

        public long? NumOfProducts { get; set; }

        public ResultRate Rate { get; set; }

        public string Sheba { get; set; }

        public string Phone { get; set; }

        public string SsoId { get; set; }

        public static ResultBusiness Create(ResponseBusiness data)
        {
            if (data == null)
                return null;

            return new ResultBusiness()
            {
                Id = data.Id,
                Name = data.Name,
                Image = data.Image,
                NumOfProducts = data.NumOfProducts,
                Rate = ResultRate.Create(data.Rate),
                Sheba = data.Sheba,
                Phone = data.Phone,
                SsoId = data.SsoId,
            };
        }

    }
}
