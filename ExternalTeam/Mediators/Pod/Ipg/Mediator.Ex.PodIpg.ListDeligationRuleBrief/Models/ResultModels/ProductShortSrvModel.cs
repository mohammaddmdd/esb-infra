using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class ProductShortSrvResult
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal? Price { get; set; }

        public List<AttributeValueSrvResult> AttributeValues { get; set; }

        public string TemplateCode { get; set; }

        public CurrencySrvResult Currency { get; set; }

        public BusinessSoftSrvResult Business { get; set; }

        public static ProductShortSrvResult Set(ProductShortSrv response)
        {
            if (response == null)
                return null;

            return new ProductShortSrvResult
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Price = response.Price,
                AttributeValues = response.AttributeValues?.Select(AttributeValueSrvResult.Set).ToList(),
                TemplateCode = response.TemplateCode,
                Currency = CurrencySrvResult.Set(response.Currency),
                Business = BusinessSoftSrvResult.Set(response.Business)
            };
        }
    }
}
