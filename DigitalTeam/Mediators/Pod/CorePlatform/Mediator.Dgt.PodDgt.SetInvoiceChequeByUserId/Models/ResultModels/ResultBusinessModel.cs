using Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.SetInvoiceChequeByUserId.Models.ResultModels
{
    public class ResultBusiness
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public long? NumOfProducts { get; set; }

        public ResultRate Rate { get; set; }

        public string Iban { get; set; }

        public string SsoId { get; set; }

        public string Image { get; set; }

        public string Phone { get; set; }

        public static ResultBusiness Create(ResponseBusiness data)
        {
            if (data == null)
                return null;

            return new ResultBusiness()
            {
                Id = data.Id,
                Name = data.Name,
                NumOfProducts = data.NumOfProducts,
                SsoId = data.SsoId,
                Iban = data.Sheba,
                Image = data.Image,
                Phone = data.Phone,
                Rate = ResultRate.Create(data.Rate)
            };
        }
    }
}