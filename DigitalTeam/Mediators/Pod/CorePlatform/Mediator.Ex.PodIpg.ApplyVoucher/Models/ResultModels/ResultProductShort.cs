using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultProductShort
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal? Price { get; set; }

        public List<ResultAttributeValue> AttributeValues { get; set; }

        public string TemplateCode { get; set; }

        public ResultCurrency Currency { get; set; }

        public ResultBusiness Business { get; set; }

        internal static ResultProductShort Create(ResponseProductShortSrv data)
        {
            if (data == null)
                return null;

            return new ResultProductShort()
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                Price = data.Price,
                AttributeValues = ResultAttributeValue.Create(data.AttributeValues),
                TemplateCode = data.TemplateCode,
                Currency = ResultCurrency.Create(data.Currency),
                Business=ResultBusiness.Create(data.Business)
            };
        }
    }
}
