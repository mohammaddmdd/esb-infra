using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class ProductShortSrv
    {
        public long? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal? Price { get; set; }
        public List<AttributeValueSrv> AttributeValues { get; set; }
        public string TemplateCode { get; set; }
        public CurrencySrv Currency { get; set; }
        public ProductShortBusinessSoftSrv Business { get; set; }

        public static ProductShortSrv Set(ResponseResultModels.ProductShortSrv product)
        {
            if (product == null)
                return null;

            return new ProductShortSrv()
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                AttributeValues = product.AttributeValues?.Select(AttributeValueSrv.Set)?.ToList(),
                Business = ProductShortBusinessSoftSrv.Set(product.Business),
                Currency = CurrencySrv.Set(product.Currency),
                TemplateCode = product.TemplateCode
            };
        }
    }

    #region CurrencySrv

    public class CurrencySrv
    {
        public string Code { get; set; }
        public string Name { get; set; }

        public static CurrencySrv Set(ResponseResultModels.CurrencySrv currency)
        {
            if (currency == null)
                return null;

            return new CurrencySrv()
            {
                Code = currency.Code,
                Name = currency.Name,
            };
        }
    }

    #endregion

    #region AttributeValueSrv

    public class AttributeValueSrv
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

        public static AttributeValueSrv Set(ResponseResultModels.AttributeValueSrv attribute)
        {
            if (attribute == null)
                return null;

            return new AttributeValueSrv()
            {
                Code = attribute.Code,
                Name = attribute.Name,
                Value = attribute.Value
            };
        }
    }

    #endregion
}
