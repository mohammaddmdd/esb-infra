using Mediator.Dgt.PodDgt.SetInvoiceCheque.Models.ResponseModels;

namespace Mediator.Dgt.PodDgt.SetInvoiceCheque.Models.ResultModels
{
    public class ResultBusiness
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public long? NumOfProducts { get; set; }

        public ResultRate Rate { get; set; }

        public string SsoId { get; set; }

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
                Rate = ResultRate.Create(data.Rate)
            };
        }
    }
}