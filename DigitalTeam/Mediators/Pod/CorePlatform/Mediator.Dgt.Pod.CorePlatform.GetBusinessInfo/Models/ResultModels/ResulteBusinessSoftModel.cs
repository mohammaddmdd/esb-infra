using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResulteBusinessSoft
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Image { get; set; }

        public long? NumberOfProducts { get; set; }

        public string Iban { get; set; }

        public string SsoId { get; set; }


        public static ResulteBusinessSoft Create(ResponseBusinessSoft response)
        {
            if (response == null)
                return null;

            return new ResulteBusinessSoft()
            {
                Id = response.Id,
                Iban = response.Sheba,
                Image = response.Image,
                Name = response.Name,
                NumberOfProducts = response.NumberOfProducts,
                SsoId = response.SsoId

            };
        }



    }
}
